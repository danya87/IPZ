using lab2_5.Request;

namespace lab2_5.Entity;

/// <summary>Стан головного вікна: хто увійшов і останній отриманий баланс.</summary>
public class MainViewModel : BindableBase
{
    private string _balanceText = "Баланс: натисніть «Подивитися баланс».";
    private bool _isBusy;

    public string Title => $"{AppSession.FullName}, картка {AppSession.CardMask}";

    public string BalanceText
    {
        get => _balanceText;
        set => Set(ref _balanceText, value);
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

    public async Task LoadBalanceAsync()
    {
        IsBusy = true;
        try
        {
            var info = await BalanceRequest.Send();
            BalanceText = $"Баланс: {info.Balance:N0} грн";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Після внесення/зняття показаний баланс застарів – просимо оновити.</summary>
    public void ResetBalance()
    {
        BalanceText = "Баланс: натисніть «Подивитися баланс».";
    }
}
