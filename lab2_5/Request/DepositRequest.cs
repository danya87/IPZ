using lab2_5.Entity;

namespace lab2_5.Request;

/// <summary>Сценарій «Внести гроші у банкомат» (лаб. 2 – мок).</summary>
public static class DepositRequest
{
    public static Task<CashResult> Send(int amount) =>
        MockServer.Run(() => MockServer.Deposit(amount));
}
