using Microsoft.Maui.Storage;

namespace ShoppingApp.Views;

public partial class LogoutPage : ContentPage
{
    public LogoutPage()
    {
        Preferences.Remove("UserId");
        Preferences.Remove("Username");
        Shell.Current.GoToAsync("//MainPage");
    }
}
