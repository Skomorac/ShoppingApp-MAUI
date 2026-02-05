using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingApp.Services;

namespace ShoppingApp.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IApiService _apiService;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    public LoginViewModel(IApiService apiService)
    {
        _apiService = apiService;
    }

    [RelayCommand]
    private async Task Login()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            return;

        IsBusy = true;

        // Ovdje ćemo kasnije pozvati tvoj API
        // var result = await _apiService.LoginAsync(Username, Password);

        var result = await _apiService.LoginAsync(Username, Password);
        if (result != null)
        {
            Preferences.Default.Set("userId", result.UserId);
            Preferences.Default.Set("username", result.Username);
            await Shell.Current.GoToAsync("//TasksPage");
        }
        else
        {
            await Shell.Current.DisplayAlertAsync("Greška", "Pogrešno korisničko ime ili lozinka.", "OK");
        }

        IsBusy = false;
    }
}