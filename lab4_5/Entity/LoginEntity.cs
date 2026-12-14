using System.Text.RegularExpressions;

namespace lab4_5.Entity;

public class LoginEntity : BindableBase
{
    private static readonly Regex CardRegex = new(@"^\d{16}$");
    private static readonly Regex ValidThruRegex = new(@"^(0[1-9]|1[0-2])/\d{2}$");
    private static readonly Regex CvcRegex = new(@"^\d{3}$");

    private string _cardNumber = "";
    private string _validThru = "";
    private string _cvc = "";
    private string _errorText = "";
    private bool _isBusy;

    public string CardNumber
    {
        get => _cardNumber;
        set => Set(ref _cardNumber, value);
    }

    public string ValidThru
    {
        get => _validThru;
        set => Set(ref _validThru, value);
    }

    public string Cvc
    {
        get => _cvc;
        set => Set(ref _cvc, value);
    }

    public string ErrorText
    {
        get => _errorText;
        set => Set(ref _errorText, value);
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

    /// <summary>Ті самі правила, що й на сервері: помилку видно одразу, без запиту.</summary>
    public string Validate()
    {
        if (!CardRegex.IsMatch(CardNumber.Replace(" ", ""))) return "Номер картки має містити 16 цифр.";
        if (!ValidThruRegex.IsMatch(ValidThru.Trim())) return "Термін дії має бути у форматі ММ/РР, наприклад 08/28.";
        if (!CvcRegex.IsMatch(Cvc)) return "CVC має містити 3 цифри.";
        return "";
    }
}
