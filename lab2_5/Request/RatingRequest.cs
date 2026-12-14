using lab2_5.Entity;

namespace lab2_5.Request;

/// <summary>Сценарій «Рейтинг клієнтів» (лаб. 2 – мок).</summary>
public static class RatingRequest
{
    public static Task<List<RatingRow>> Send() =>
        MockServer.Run(() => MockServer.GetRating());
}
