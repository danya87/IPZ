using System.Text.RegularExpressions;
using lab2_5.Entity;
using lab2_5.Infrastructure;

namespace lab2_5.Request;

/// <summary>
/// Лаба 2: «сервер» у пам'яті – мережі й БД немає. Правила й тексти помилок такі самі, як у справжньому сервері (лаба 3).
/// LIB_MOCK_DOWN=1 імітує недоступний сервер. Операції банкомата – у MockServer.Domain.cs (partial).
/// </summary>
public static partial class MockServer
{
    private const int LatencyMs = 150;
    private static readonly object Sync = new();

    private class MockAccount
    {
        public int Id;
        public string FullName = "";
        public string CardNumber = "";
        public string ValidThru = "";
        public string Cvc = "";
        public long Balance;
    }

    private static readonly List<MockAccount> Accounts = new();
    private static readonly Dictionary<string, int> Sessions = new();

    static MockServer()
    {
        foreach (var (id, name, card, valid, cvc, balance) in MockData.Accounts)
            Accounts.Add(new MockAccount { Id = id, FullName = name, CardNumber = card, ValidThru = valid, Cvc = cvc, Balance = balance });
    }

    /// <summary>Імітація відповіді сервера: затримка (видно індикатор) + можливий збій «мережі».</summary>
    public static async Task<T> Run<T>(Func<T> action)
    {
        await Task.Delay(LatencyMs);
        if (Environment.GetEnvironmentVariable("LIB_MOCK_DOWN") == "1")
            throw new ApiException("SERVER_UNAVAILABLE", "Не вдалося підключитися до сервера. Запустіть серверну частину.");
        T result;
        lock (Sync)
        {
            result = action();
        }

        return await Task.FromResult(result);
    }

    public static string MaskCard(string card) => "**** **** **** " + card[^4..];

    public static LoginInfo Login(string cardNumber, string validThru, string cvc)
    {
        var card = cardNumber.Replace(" ", "");
        if (!Regex.IsMatch(card, @"^\d{16}$")) throw new ApiException("VALIDATION", "Номер картки має містити 16 цифр.");
        if (!Regex.IsMatch(validThru, @"^(0[1-9]|1[0-2])/\d{2}$")) throw new ApiException("VALIDATION", "Термін дії має бути у форматі ММ/РР, наприклад 08/28.");
        if (!Regex.IsMatch(cvc, @"^\d{3}$")) throw new ApiException("VALIDATION", "CVC має містити 3 цифри.");
        var a = Accounts.FirstOrDefault(x => x.CardNumber == card)
                ?? throw new ApiException("USER_NOT_FOUND", "Картку з таким номером не знайдено.");
        if (a.ValidThru != validThru) throw new ApiException("WRONG_VALID_THRU", "Невірний термін дії картки.");
        if (a.Cvc != cvc) throw new ApiException("WRONG_CVC", "Невірний CVC.");
        var token = Guid.NewGuid().ToString("N");
        Sessions[token] = a.Id;
        return new LoginInfo { AccountId = a.Id, FullName = a.FullName, CardMask = MaskCard(a.CardNumber), Token = token };
    }

    public static void Logout()
    {
        if (!Sessions.Remove(AppSession.Token)) throw Unauthorized();
    }

    /// <summary>Клієнт за поточним токеном або UNAUTHORIZED.</summary>
    private static MockAccount RequireAccount()
    {
        if (!Sessions.TryGetValue(AppSession.Token, out var id)) throw Unauthorized();
        return Accounts.First(a => a.Id == id);
    }

    private static ApiException Unauthorized() =>
        new("UNAUTHORIZED", "Сесія не активна або завершилась. Увійдіть у систему знову.");
}
