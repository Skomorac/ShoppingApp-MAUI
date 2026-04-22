using Microsoft.Maui.Storage;
using ShoppingApp.Services;

namespace ShoppingApp.Views;

public partial class RegisterPage : ContentPage
{
    private readonly IApiService _apiService;

    public RegisterPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;
        var username = UsernameEntry.Text?.Trim();
        var email = EmailEntry.Text?.Trim();
        var password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ErrorLabel.Text = "Sva polja su obavezna.";
            ErrorLabel.IsVisible = true;
            return;
        }

        var result = await _apiService.RegisterAsync(username, email, password);
        if (result.Success)
        {
            // Spremi korisnika u Preferences
            Preferences.Set("UserId", username);
            Preferences.Set("Username", username);
            await DisplayAlertAsync("Uspjeh", "Registracija uspješna!", "OK");
            await Shell.Current.GoToAsync("//TasksPage");
        }
        else
        {
            ErrorLabel.Text = result.ErrorMessage ?? "Registracija nije uspjela.";
            ErrorLabel.IsVisible = true;
        }
    }
}
