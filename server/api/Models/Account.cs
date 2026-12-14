namespace lab4_5.Server.api.Models;

/// <summary>Клієнт банку з банківською карткою (вхід у банкомат: номер картки + термін дії + CVC).</summary>
public class Account
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string CardNumber { get; set; } = "";
    public string ValidThru { get; set; } = "";   // ММ/РР
    public string CvcHash { get; set; } = "";
    public long Balance { get; set; }             // цілі гривні
    public DateTime CreatedAt { get; set; }
}
