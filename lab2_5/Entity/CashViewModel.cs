using lab2_5.Infrastructure;
using lab2_5.Request;

namespace lab2_5.Entity;

/// <summary>Стан вікон «Внести гроші» / «Зняти гроші»: введена сума, помилка, результат.</summary>
public class CashViewModel : BindableBase
{
    public const int MaxAmount = 50000;

    private string _amountText = "";
    private string _errorText = "";
    private string _statusText = "";
    private bool _isBusy;

    public string AmountText
    {
        get => _amountText;
        set => Set(ref _amountText, value);
    }

    public string ErrorText
    {
        get => _errorText;
        set => Set(ref _errorText, value);
    }

    public string StatusText
    {
        get => _statusText;
        set => Set(ref _statusText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (Set(ref _isBusy, value)) OnPropertyChanged(nameof(IsIdle));
        }
    }

    public bool IsIdle => !IsBusy;

    /// <summary>Сума як ціле число грн або текст помилки (ті самі правила, що на сервері).</summary>
    public bool TryGetAmount(string action, out int amount)
    {
        ErrorText = "";
        if (!int.TryParse(AmountText.Trim(), out amount) || amount < 1 || amount > MaxAmount)
        {
            ErrorText = $"Сума {action} має бути цілим числом від 1 до {MaxAmount} грн.";
            return false;
        }

        return true;
    }

    public async Task<bool> DepositAsync()
    {
        if (!TryGetAmount("внесення", out var amount)) return false;
        return await RunAsync(async () =>
        {
            var r = await DepositRequest.Send(amount);
            StatusText = $"Внесено {r.Amount:N0} грн. Баланс: {r.Balance:N0} грн.";
        });
    }

    public async Task<bool> WithdrawAsync()
    {
        if (!TryGetAmount("зняття", out var amount)) return false;
        return await RunAsync(async () =>
        {
            var r = await WithdrawRequest.Send(amount);
            StatusText = $"Видано {r.Amount:N0} грн. Баланс: {r.Balance:N0} грн.";
        });
    }

    // Очікувану помилку сервера показуємо під формою, решту віддаємо вікну (ErrorHelper).
    private async Task<bool> RunAsync(Func<Task> action)
    {
        IsBusy = true;
        try
        {
            await action();
            AmountText = "";
            return true;
        }
        catch (ApiException ex) when (ex.Code != "UNAUTHORIZED")
        {
            ErrorText = ex.Message;
            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
