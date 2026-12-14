using System.Windows;
using lab2_5.Entity;
using lab2_5.Infrastructure;

namespace lab2_5.Pages;

/// <summary>Сценарій «Рейтинг клієнтів»: список завантажується при відкритті вікна.</summary>
public partial class RatingWindow : Window
{
    private readonly RatingViewModel _vm = new();

    public RatingWindow()
    {
        InitializeComponent();
        DataContext = _vm;
        Loaded += RefreshClick;
    }

    private async void RefreshClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await _vm.LoadAsync();
        }
        catch (Exception ex)
        {
            _vm.StatusText = "Не вдалося завантажити рейтинг.";
            ErrorHelper.Show(ex, "завантажити рейтинг клієнтів", this);
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
