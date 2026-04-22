using Microsoft.Maui.Storage;

namespace ShoppingApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            SetMenuVisibility();
        }

        public void SetMenuVisibility()
        {
            var isLoggedIn = !string.IsNullOrEmpty(Preferences.Get("UserId", null));
            // Pristup stavkama menija po imenu
            this.FindByName<FlyoutItem>("LoginMenuItem").IsVisible = !isLoggedIn;
            this.FindByName<FlyoutItem>("RegisterMenuItem").IsVisible = !isLoggedIn;
            this.FindByName<FlyoutItem>("LogoutMenuItem").IsVisible = isLoggedIn;
            this.FindByName<FlyoutItem>("TasksMenuItem").IsVisible = true;
        }
    }
}
