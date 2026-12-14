using lab2_5.Entity;
using lab2_5.Infrastructure;

namespace lab2_5.Request;

/// <summary>Мок операцій банкомата: баланс, внесення, зняття, рейтинг (ті самі правила й помилки, що на сервері).</summary>
public static partial class MockServer
{
    private const int MaxAmount = 50000;

    // історія операцій, з якої рахується рейтинг (нові операції додаються сюди)
    private static readonly List<(int AccountId, bool IsWithdraw, long Amount)> History = new(MockData.Transactions);

    public static BalanceInfo GetBalance()
    {
        var a = RequireAccount();
        return new BalanceInfo { FullName = a.FullName, CardMask = MaskCard(a.CardNumber), Balance = a.Balance };
    }

    public static CashResult Deposit(int amount)
    {
        var a = RequireAccount();
        CheckAmount(amount, "внесення");
        a.Balance += amount;
        History.Add((a.Id, false, amount));
        return new CashResult { Amount = amount, Balance = a.Balance };
    }

    public static CashResult Withdraw(int amount)
    {
        var a = RequireAccount();
        CheckAmount(amount, "зняття");
        if (a.Balance < amount)
            throw new ApiException("INSUFFICIENT_FUNDS", $"Недостатньо коштів на рахунку. Доступно: {a.Balance} грн.");
        a.Balance -= amount;
        History.Add((a.Id, true, amount));
        return new CashResult { Amount = amount, Balance = a.Balance };
    }

    /// <summary>Рейтинг: більша сума знятих грошей – вище місце; далі кількість зняттів, далі ПІБ. Найкращі 20.</summary>
    public static List<RatingRow> GetRating()
    {
        RequireAccount();
        if (Accounts.Count == 0) throw new ApiException("NOT_FOUND", "Клієнтів у базі даних не знайдено.");
        return Accounts
            .Select(a => new
            {
                a.FullName,
                Sum = History.Where(h => h.AccountId == a.Id && h.IsWithdraw).Sum(h => h.Amount),
                Count = History.Count(h => h.AccountId == a.Id && h.IsWithdraw)
            })
            .OrderByDescending(x => x.Sum).ThenByDescending(x => x.Count).ThenBy(x => x.FullName, StringComparer.InvariantCulture)
            .Take(20)
            .Select((x, i) => new RatingRow { Place = i + 1, FullName = x.FullName, Withdrawn = x.Sum, Count = x.Count })
            .ToList();
    }

    private static void CheckAmount(int amount, string what)
    {
        if (amount < 1 || amount > MaxAmount)
            throw new ApiException("VALIDATION", $"Сума {what} має бути цілим числом від 1 до {MaxAmount} грн.");
    }
}
