using lab4_5.Entity;

namespace lab4_5.Request;

/// <summary>Сценарій «Рейтинг клієнтів»: команда rating (data – масив рядків рейтингу).</summary>
public static class RatingRequest
{
    public static async Task<List<RatingRow>> Send()
    {
        var data = await NetworkClient.SendAsync(new { command = "rating", token = AppSession.Token });
        return NetworkClient.Read<List<RatingRow>>(data);
    }
}
