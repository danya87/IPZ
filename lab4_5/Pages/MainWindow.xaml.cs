using System.Windows;
using lab4_5.Entity;
using lab4_5.Infrastructure;
using lab4_5.Pages;
using lab4_5.Request;

namespace lab4_5;

/// <summary>Головне меню банкомата після входу.</summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    private async void BalanceClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await _vm.LoadBalanceAsync();
        }
        catch (Exception ex)
        {
            ErrorHelper.Show(ex, "отримати баланс", this);
        }
    }

    private void DepositClick(object sender, RoutedEventArgs e)
    {
        new DepositWindow { Owner = this }.ShowDialog();
        _vm.ResetBalance();
    }

    private void WithdrawClick(object sender, RoutedEventArgs e)
    {
        new WithdrawWindow { Owner = this }.ShowDialog();
        _vm.ResetBalance();
    }

    private void RatingClick(object sender, RoutedEventArgs e)
    {
        new RatingWindow { Owner = this }.ShowDialog();
    }

    private async void LogoutClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await LogoutRequest.Send();
        }
        catch (Exception ex)
        {
            // сервер недоступний або сесія вже завершилась – на клієнті виходимо в будь-якому разі
            if (ex is not ApiException) ErrorHelper.Show(ex, "повідомити сервер про вихід", this);
        }

        WindowNavigator.ToLogin();
    }
}
