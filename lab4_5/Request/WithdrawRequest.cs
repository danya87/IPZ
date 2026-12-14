using lab4_5.Entity;

namespace lab4_5.Request;

/// <summary>Сценарій «Зняти гроші у банкомат»: команда withdraw.</summary>
public static class WithdrawRequest
{
    public static async Task<CashResult> Send(int amount)
    {
        var data = await NetworkClient.SendAsync(new { command = "withdraw", token = AppSession.Token, amount = amount });
        return NetworkClient.Read<CashResult>(data);
    }
}
