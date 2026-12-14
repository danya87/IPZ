using lab4_5.Entity;

namespace lab4_5.Request;

/// <summary>Сценарій «Вхід у систему»: команда login.</summary>
public static class LoginRequest
{
    public static async Task<LoginInfo> Send(string cardNumber, string validThru, string cvc)
    {
        var data = await NetworkClient.SendAsync(new { command = "login", cardNumber = cardNumber, validThru = validThru, cvc = cvc });
        return NetworkClient.Read<LoginInfo>(data);
    }
}
