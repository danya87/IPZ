namespace lab4_5.Entity;

public class LoginInfo
{
    public int AccountId { get; set; }
    public string FullName { get; set; } = "";
    public string CardMask { get; set; } = "";
    public string Token { get; set; } = "";
}

/// <summary>Відповідь «Подивитися баланс».</summary>
public class BalanceInfo
{
    public string FullName { get; set; } = "";
    public string CardMask { get; set; } = "";
    public long Balance { get; set; }
}

/// <summary>Відповідь на внесення/зняття готівки: сума операції і новий баланс.</summary>
public class CashResult
{
    public long Amount { get; set; }
    public long Balance { get; set; }
}

/// <summary>Рядок рейтингу клієнтів за сумою знятих у банкоматі коштів.</summary>
public class RatingRow
{
    public int Place { get; set; }
    public string FullName { get; set; } = "";
    public long Withdrawn { get; set; }
    public int Count { get; set; }
}
