using System.Linq;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingApp.Models;
using ShoppingApp.Services;

namespace ShoppingApp.ViewModels;

public partial class TasksViewModel : ObservableObject
{
    private readonly IApiService _apiService;

    // ObservableCollection je ključna - ona javlja UI-ju da se lista promijenila
    [ObservableProperty]
    private ObservableCollection<TaskItem> _tasks = new();

    [ObservableProperty]
    private bool _isRefreshing;

    [ObservableProperty]
    private string _countText = "Preostalo za uraditi: 0";

    public TasksViewModel(IApiService apiService)
    {
        _apiService = apiService;
    }

    [RelayCommand]
    public async Task LoadTasksAsync()
    {
        IsRefreshing = true;

        var userId = Preferences.Default.Get("userId", string.Empty);

        if (string.IsNullOrEmpty(userId))
        {
            IsRefreshing = false;
            return;
        }

        var result = await _apiService.GetTasksAsync(userId);

        var sortedTasks = result.OrderBy(t => t.Completed).ToList();

        Tasks = new ObservableCollection<TaskItem>(sortedTasks);
        UpdateCount();

        IsRefreshing = false;
    }

    private void UpdateCount()
    {
        int count = Tasks.Count(t => !t.Completed);
        CountText = $"Preostalo za uraditi: {count}";
    }

    [RelayCommand]
    public async Task ToggleTaskAsync(TaskItem task)
    {
        if (task == null) return;

        var updatedTask = await _apiService.ToggleTaskAsync(task.Id);

        if (updatedTask != null)
        {
            task.Completed = updatedTask.Completed;

            var sorted = Tasks.OrderBy(t => t.Completed).ToList();

            Tasks = new ObservableCollection<TaskItem>(sorted);
            UpdateCount();
        }
    }
}