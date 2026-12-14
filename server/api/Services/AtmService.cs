using lab4_5.Server.api.Models;
using lab4_5.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_5.Server.api.Services;

public record BalanceResult(string FullName, string CardMask, long Balance);
public record CashResult(long Amount, long Balance);
public record RatingRow(int Place, string FullName, long Withdrawn, int Count);

/// <summary>Операції банкомата: баланс, внесення, зняття готівки, рейтинг клієнтів за знятими коштами.</summary>
public class AtmService
{
    public const int MaxAmount = 50000;
    private const int RatingSize = 20;

    private readonly AppDbContext _db;

    public AtmService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<BalanceResult> BalanceAsync(int accountId, CancellationToken ct)
    {
        var a = await _db.Accounts.FirstOrDefaultAsync(x => x.Id == accountId, ct)
                ?? throw new AppException("NOT_FOUND", "Рахунок клієнта не знайдено.");
        return new BalanceResult(a.FullName, AuthService.MaskCard(a.CardNumber), a.Balance);
    }

    /// <summary>Внесення: валідація → запис операції в БД → збільшення основного рахунку (в одній транзакції).</summary>
    public async Task<CashResult> DepositAsync(int accountId, int amount, CancellationToken ct)
    {
        CheckAmount(amount, "внесення");
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        var n = await _db.Accounts.Where(a => a.Id == accountId)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.Balance, a => a.Balance + amount), ct);
        if (n == 0) throw new AppException("NOT_FOUND", "Рахунок клієнта не знайдено.");
        var balance = await _db.Accounts.Where(a => a.Id == accountId).Select(a => a.Balance).FirstAsync(ct);
        _db.Transactions.Add(new Transaction { AccountId = accountId, Kind = Transaction.Deposit, Amount = amount, BalanceAfter = balance, CreatedAt = DateTime.Now });
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return new CashResult(amount, balance);
    }

    /// <summary>Зняття: валідація → перевірка доступного балансу → запис операції та оновлення балансу (атомарно).</summary>
    public async Task<CashResult> WithdrawAsync(int accountId, int amount, CancellationToken ct)
    {
        CheckAmount(amount, "зняття");
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        var n = await _db.Accounts.Where(a => a.Id == accountId && a.Balance >= amount)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.Balance, a => a.Balance - amount), ct);
        if (n == 0)
        {
            var have = await _db.Accounts.Where(a => a.Id == accountId).Select(a => (long?)a.Balance).FirstOrDefaultAsync(ct)
                       ?? throw new AppException("NOT_FOUND", "Рахунок клієнта не знайдено.");
            throw new AppException("INSUFFICIENT_FUNDS", $"Недостатньо коштів на рахунку. Доступно: {have} грн.");
        }

        var balance = await _db.Accounts.Where(a => a.Id == accountId).Select(a => a.Balance).FirstAsync(ct);
        _db.Transactions.Add(new Transaction { AccountId = accountId, Kind = Transaction.Withdraw, Amount = amount, BalanceAfter = balance, CreatedAt = DateTime.Now });
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return new CashResult(amount, balance);
    }

    /// <summary>
    /// Рейтинг клієнтів: чим більше готівки клієнт зняв у банкоматі (сума грн), тим вище місце;
    /// за однакової суми – більша кількість зняттів, потім ПІБ за абеткою. Повертає найкращих 20.
    /// </summary>
    public async Task<List<RatingRow>> RatingAsync(CancellationToken ct)
    {
        var accounts = await _db.Accounts.Select(a => new { a.Id, a.FullName }).ToListAsync(ct);
        if (accounts.Count == 0)
            throw new AppException("NOT_FOUND", "Клієнтів у базі даних не знайдено.");

        var sums = (await _db.Transactions.Where(t => t.Kind == Transaction.Withdraw)
                .GroupBy(t => t.AccountId)
                .Select(g => new { Id = g.Key, Sum = g.Sum(t => t.Amount), Count = g.Count() })
                .ToListAsync(ct))
            .ToDictionary(x => x.Id);

        return accounts
            .Select(a => new { a.FullName, Sum = sums.TryGetValue(a.Id, out var s) ? s.Sum : 0, Count = sums.TryGetValue(a.Id, out var s2) ? s2.Count : 0 })
            .OrderByDescending(x => x.Sum).ThenByDescending(x => x.Count).ThenBy(x => x.FullName, StringComparer.InvariantCulture)
            .Take(RatingSize)
            .Select((x, i) => new RatingRow(i + 1, x.FullName, x.Sum, x.Count))
            .ToList();
    }

    private static void CheckAmount(int amount, string what)
    {
        if (amount < 1 || amount > MaxAmount)
            throw new AppException("VALIDATION", $"Сума {what} має бути цілим числом від 1 до {MaxAmount} грн.");
    }
}
