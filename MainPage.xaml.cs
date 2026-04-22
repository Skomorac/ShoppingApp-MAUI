using Microsoft.Maui.Storage;
using ShoppingApp.Services;
using ShoppingApp.ViewModels;

namespace ShoppingApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage(LoginViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
