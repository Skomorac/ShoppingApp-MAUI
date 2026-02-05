using ShoppingApp.ViewModels;

namespace ShoppingApp.Views;

public partial class TasksPage : ContentPage
{
    public TasksPage(TasksViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Automatski učitaj taskove kad se stranica otvori
        var vm = (TasksViewModel)BindingContext;
        await vm.LoadTasksAsync();
    }
}