using System.Windows;
using lab4_5.Entity;
using lab4_5.Infrastructure;

namespace lab4_5.Pages;

/// <summary>Сценарій «Внести гроші у банкомат»: після успішного внесення пропонуємо внести ще.</summary>
public partial class DepositWindow : Window
{
    private readonly CashViewModel _vm = new();

    public DepositWindow()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    private async void DepositClick(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!await _vm.DepositAsync()) return;

            var again = MessageBox.Show(this, _vm.StatusText + "\nВнести ще?", "Гроші внесено", MessageBoxButton.YesNo, MessageBoxImage.Information);
            if (again == MessageBoxResult.No) Close();
            else AmountTextBox.Focus();
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "внести гроші", this);
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
