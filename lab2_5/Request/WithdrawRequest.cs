using lab2_5.Entity;

namespace lab2_5.Request;

/// <summary>Сценарій «Зняти гроші у банкомат» (лаб. 2 – мок).</summary>
public static class WithdrawRequest
{
    public static Task<CashResult> Send(int amount) =>
        MockServer.Run(() => MockServer.Withdraw(amount));
}
