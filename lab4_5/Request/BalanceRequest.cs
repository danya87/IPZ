using lab4_5.Entity;

namespace lab4_5.Request;

/// <summary>Сценарій «Подивитися баланс на картці»: команда balance.</summary>
public static class BalanceRequest
{
    public static async Task<BalanceInfo> Send()
    {
        var data = await NetworkClient.SendAsync(new { command = "balance", token = AppSession.Token });
        return NetworkClient.Read<BalanceInfo>(data);
    }
}
