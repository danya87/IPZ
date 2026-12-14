using System.Windows;
using lab2_5.Entity;
using lab2_5.Infrastructure;
using lab2_5.Request;

namespace lab2_5;

public partial class Login : Window
{
    public LoginEntity LoginEntity { get; } = new();

    public Login()
    {
        InitializeComponent();
        DataContext = LoginEntity;
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            LoginEntity.ErrorText = LoginEntity.Validate();
            if (LoginEntity.ErrorText.Length > 0) return;

            LoginEntity.IsBusy = true;
            try
            {
                var info = await LoginRequest.Send(LoginEntity.CardNumber.Replace(" ", ""), LoginEntity.ValidThru.Trim(), LoginEntity.Cvc);
                AppSession.Start(info);
            }
            finally
            {
                LoginEntity.IsBusy = false;
            }

            var main = new MainWindow();
            main.Show();
            Close();
        }
        catch (Exception ex)
        {
            if (ex is ApiException api)
                LoginEntity.ErrorText = api.Message; // очікувана помилка – текст під формою, без зайвого діалогу
            else
                ErrorHelper.Show(ex, "виконати вхід", this);
        }
    }

    // PasswordBox не підтримує прив'язку даних – переносимо значення у модель вручну.
    private void CvcBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        LoginEntity.Cvc = CvcBox.Password;
    }
}
