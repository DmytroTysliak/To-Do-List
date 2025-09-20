using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DataBase.Data;
using DataBase.Model;
using System.Collections.ObjectModel;
using SQLite;


namespace DataBase.MVVM
{

	public partial class MainViewModel : ObservableObject
	{
		private readonly TodoDatabase _database;

		[ObservableProperty]
		private ObservableCollection<TodoItem> todoItems;

		[ObservableProperty]
		private string newTaskTitle;

		public MainViewModel()
		{
			_database = new TodoDatabase();
			LoadItems();

		}

        [ObservableProperty]
        private DateTime newTaskDate = DateTime.Today;

        [RelayCommand]
		private async void LoadItems()
		{
			var items = await _database.GetItems();
			TodoItems = new ObservableCollection<TodoItem>(items);
		}

		[RelayCommand]
		private async Task AddItem()
		{
			if (!string.IsNullOrEmpty(newTaskTitle))
			{
				var newItem = new TodoItem { Title = NewTaskTitle, DateCreated = NewTaskDate, IsCompleted = false};
				await _database.SaveItem(newItem);
				NewTaskTitle = string.Empty;
                NewTaskDate = DateTime.Today;
                LoadItems();
			}
		}

		[RelayCommand]
		private async void DeleteItem(TodoItem item)
		{
			await _database.DeleteItem(item);
			LoadItems();
		}

        [RelayCommand]
        private async Task EditItem(TodoItem item)
        {
            
            string newTitle = await Application.Current.MainPage.DisplayPromptAsync(
                "Edit Task",
                "Enter new task name:",
                initialValue: item.Title);

            if (!string.IsNullOrWhiteSpace(newTitle))
            {
                item.Title = newTitle;
                await _database.SaveItem(item);
                LoadItems(); 
            }
        }
    }
}