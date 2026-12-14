namespace lab3_5.api.Models;

public class Session
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string Token { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public Account Account { get; set; } = null!;
}
