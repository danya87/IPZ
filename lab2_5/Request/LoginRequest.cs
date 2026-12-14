using lab2_5.Entity;

namespace lab2_5.Request;

/// <summary>Сценарій «Вхід у систему» (лаб. 2 – мок).</summary>
public static class LoginRequest
{
    public static Task<LoginInfo> Send(string cardNumber, string validThru, string cvc) =>
        MockServer.Run(() => MockServer.Login(cardNumber, validThru, cvc));
}
