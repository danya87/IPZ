using System.Diagnostics;
using System.Text.Json;
using lab4_5.Server.api.Protocol;
using lab4_5.Server.api.Services;
using Microsoft.EntityFrameworkCore;

namespace lab4_5.Server.api;

/// <summary>Розбирає JSON-запит, викликає потрібний сервіс і завжди повертає JSON-відповідь.</summary>
public class CommandDispatcher
{
    private readonly ILogger<CommandDispatcher> _logger;

    public CommandDispatcher(ILogger<CommandDispatcher> logger)
    {
        _logger = logger;
    }

    public async Task<string> HandleAsync(string json, IServiceProvider services, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        string command = "?";
        try
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new AppException("BAD_JSON", "Порожній запит: очікується JSON-об'єкт.");

            JsonDocument doc;
            try
            {
                doc = JsonDocument.Parse(json);
            }
            catch (JsonException)
            {
                throw new AppException("BAD_JSON", "Некоректний запит: очікується JSON.");
            }

            using (doc)
            {
                if (doc.RootElement.ValueKind != JsonValueKind.Object)
                    throw new AppException("BAD_JSON", "Некоректний запит: очікується JSON-об'єкт.");

                var req = new Req(doc.RootElement);
                command = req.Command;
                var reply = await ExecuteAsync(command, req, services, ct);
                _logger.LogInformation("{Command} → OK ({Ms} мс)", command, sw.ElapsedMilliseconds);
                return reply;
            }
        }
        catch (AppException ex)
        {
            _logger.LogWarning("{Command} → {Code}: {Message}", command, ex.Code, ex.Message);
            return Responses.Fail(ex.Code, ex.Message);
        }
        catch (OperationCanceledException)
        {
            throw; // таймаут/зупинку обробляє TcpServer
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "{Command}: помилка запису в БД", command);
            return Responses.Fail("DB_ERROR", "Не вдалося зберегти дані в базі. Спробуйте ще раз.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Command}: непередбачена помилка", command);
            return Responses.Fail("INTERNAL", "Внутрішня помилка сервера. Спробуйте пізніше.");
        }
    }

    private async Task<string> ExecuteAsync(string command, Req req, IServiceProvider sp, CancellationToken ct)
    {
        var auth = sp.GetRequiredService<AuthService>();
        switch (command)
        {
            case "ping":
                return Responses.Ok(new { time = DateTime.Now.ToString("s") });

            case "login":
            {
                var r = await auth.LoginAsync(req.String("cardNumber", 30), req.String("validThru", 10, allowEmpty: true),
                    req.String("cvc", 10, allowEmpty: true), ct);
                return Responses.Ok(new { accountId = r.AccountId, fullName = r.FullName, cardMask = r.CardMask, token = r.Token, expiresAt = r.ExpiresAt.ToString("s") });
            }
            case "logout":
            {
                await auth.LogoutAsync(req.String("token", 100, allowEmpty: true), ct);
                return Responses.Ok(null, "Ви успішно вийшли з системи.");
            }
            case "balance":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                return Responses.Ok(await sp.GetRequiredService<AtmService>().BalanceAsync(s.AccountId, ct));
            }
            case "deposit":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var r = await sp.GetRequiredService<AtmService>().DepositAsync(s.AccountId, req.Int("amount"), ct);
                return Responses.Ok(r, $"Внесено {r.Amount} грн.");
            }
            case "withdraw":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var r = await sp.GetRequiredService<AtmService>().WithdrawAsync(s.AccountId, req.Int("amount"), ct);
                return Responses.Ok(r, $"Видано {r.Amount} грн.");
            }
            case "rating":
            {
                await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                return Responses.Ok(await sp.GetRequiredService<AtmService>().RatingAsync(ct));
            }

            default:
                throw new AppException("UNKNOWN_COMMAND", $"Невідома команда '{command}'.");
        }
    }
}
