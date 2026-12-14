namespace lab4_5.Entity;

/// <summary>Поточна сесія клієнта (токен, отриманий від сервера після входу).</summary>
public static class AppSession
{
    public static int AccountId { get; private set; }
    public static string FullName { get; private set; } = "";
    public static string CardMask { get; private set; } = "";
    public static string Token { get; private set; } = "";
    public static bool IsLoggedIn => Token.Length > 0;

    public static void Start(LoginInfo info)
    {
        AccountId = info.AccountId;
        FullName = info.FullName;
        CardMask = info.CardMask;
        Token = info.Token;
    }

    public static void Clear()
    {
        AccountId = 0;
        FullName = "";
        CardMask = "";
        Token = "";
    }
}
