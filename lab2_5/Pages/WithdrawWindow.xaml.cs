using System.Windows;
using lab2_5.Entity;
using lab2_5.Infrastructure;

namespace lab2_5.Pages;

/// <summary>Сценарій «Зняти гроші у банкомат»: перевірка балансу на сервері, результат – під формою.</summary>
public partial class WithdrawWindow : Window
{
    private readonly CashViewModel _vm = new();

    public WithdrawWindow()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    private async void WithdrawClick(object sender, RoutedEventArgs e)
    {
        try
        {
            if (await _vm.WithdrawAsync()) AmountTextBox.Focus();
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "зняти гроші", this);
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
