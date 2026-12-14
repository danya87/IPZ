using System.Collections.ObjectModel;
using lab2_5.Request;

namespace lab2_5.Entity;

/// <summary>Рейтинг клієнтів за сумою знятих грошей.</summary>
public class RatingViewModel : BindableBase
{
    private string _statusText = "";
    private bool _isBusy;

    public ObservableCollection<RatingRow> Rows { get; } = new();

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

    public async Task LoadAsync()
    {
        IsBusy = true;
        StatusText = "Завантаження рейтингу…";
        try
        {
            var rows = await RatingRequest.Send();
            Rows.Clear();
            foreach (var r in rows) Rows.Add(r);
            StatusText = Rows.Count == 0 ? "Клієнтів не знайдено." : $"Клієнтів у рейтингу: {Rows.Count}.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
