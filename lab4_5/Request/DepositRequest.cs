using lab4_5.Entity;

namespace lab4_5.Request;

/// <summary>Сценарій «Внести гроші у банкомат»: команда deposit.</summary>
public static class DepositRequest
{
    public static async Task<CashResult> Send(int amount)
    {
        var data = await NetworkClient.SendAsync(new { command = "deposit", token = AppSession.Token, amount = amount });
        return NetworkClient.Read<CashResult>(data);
    }
}
