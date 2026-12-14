using lab2_5.Entity;

namespace lab2_5.Request;

/// <summary>Сценарій «Подивитися баланс на картці» (лаб. 2 – мок).</summary>
public static class BalanceRequest
{
    public static Task<BalanceInfo> Send() =>
        MockServer.Run(() => MockServer.GetBalance());
}
