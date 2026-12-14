namespace lab4_5.Server.api.Models;

/// <summary>Операція в банкоматі: внесення або зняття готівки.</summary>
public class Transaction
{
    public const string Deposit = "Deposit";
    public const string Withdraw = "Withdraw";

    public int Id { get; set; }
    public int AccountId { get; set; }
    public string Kind { get; set; } = "";
    public long Amount { get; set; }
    public long BalanceAfter { get; set; }
    public DateTime CreatedAt { get; set; }

    public Account Account { get; set; } = null!;
}
