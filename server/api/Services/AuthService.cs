using System.Security.Cryptography;
using System.Text.RegularExpressions;
using lab4_5.Server.api.Models;
using lab4_5.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_5.Server.api.Services;

public record LoginResult(int AccountId, string FullName, string CardMask, string Token, DateTime ExpiresAt);

public class AuthService
{
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(8);
    private static readonly Regex CardRegex = new(@"^\d{16}$", RegexOptions.Compiled);
    private static readonly Regex ValidThruRegex = new(@"^(0[1-9]|1[0-2])/\d{2}$", RegexOptions.Compiled);
    private static readonly Regex CvcRegex = new(@"^\d{3}$", RegexOptions.Compiled);

    private readonly AppDbContext _db;
    private readonly PasswordHasher _hasher;

    public AuthService(AppDbContext db, PasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    /// <summary>«**** **** **** 1234» – номер картки в повідомленнях і списках.</summary>
    public static string MaskCard(string cardNumber) =>
        "**** **** **** " + (cardNumber.Length >= 4 ? cardNumber[^4..] : cardNumber);

    /// <summary>Вхід: перевірка формату → пошук клієнта → перевірка терміну дії та CVC → створення сесії.</summary>
    public async Task<LoginResult> LoginAsync(string cardNumber, string validThru, string cvc, CancellationToken ct)
    {
        var card = cardNumber.Replace(" ", "");
        if (!CardRegex.IsMatch(card))
            throw new AppException("VALIDATION", "Номер картки має містити 16 цифр.");
        if (!ValidThruRegex.IsMatch(validThru))
            throw new AppException("VALIDATION", "Термін дії має бути у форматі ММ/РР, наприклад 08/28.");
        if (!CvcRegex.IsMatch(cvc))
            throw new AppException("VALIDATION", "CVC має містити 3 цифри.");

        var account = await _db.Accounts.FirstOrDefaultAsync(a => a.CardNumber == card, ct);
        if (account == null)
            throw new AppException("USER_NOT_FOUND", "Картку з таким номером не знайдено.");
        if (account.ValidThru != validThru)
            throw new AppException("WRONG_VALID_THRU", "Невірний термін дії картки.");
        if (!_hasher.Verify(cvc, account.CvcHash))
            throw new AppException("WRONG_CVC", "Невірний CVC.");

        var now = DateTime.Now;
        var session = new Session
        {
            AccountId = account.Id,
            Token = Base64Url(RandomNumberGenerator.GetBytes(32)),
            CreatedAt = now,
            ExpiresAt = now + SessionLifetime
        };
        _db.Sessions.Add(session);
        await _db.SaveChangesAsync(ct);
        return new LoginResult(account.Id, account.FullName, MaskCard(account.CardNumber), session.Token, session.ExpiresAt);
    }

    /// <summary>Повертає активну сесію або кидає UNAUTHORIZED.</summary>
    public async Task<Session> RequireSessionAsync(string token, CancellationToken ct)
    {
        var s = await _db.Sessions.Include(x => x.Account).FirstOrDefaultAsync(x => x.Token == token, ct);
        if (s == null || s.ClosedAt != null || s.ExpiresAt <= DateTime.Now)
            throw new AppException("UNAUTHORIZED", "Сесія не активна або завершилась. Увійдіть у систему знову.");
        return s;
    }

    /// <summary>Вихід: перевірка сесії → закриття сесії в БД.</summary>
    public async Task LogoutAsync(string token, CancellationToken ct)
    {
        var s = await RequireSessionAsync(token, ct);
        s.ClosedAt = DateTime.Now;
        await _db.SaveChangesAsync(ct);
    }

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
