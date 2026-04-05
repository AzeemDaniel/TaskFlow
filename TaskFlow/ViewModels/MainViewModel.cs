using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using TaskFlow.Models;

namespace TaskFlow.ViewModels
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object parameter) => _execute(parameter);
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }

    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TaskItem> Tasks { get; set; } = new();

        private string _newTaskTitle;
        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set { _newTaskTitle = value; OnPropertyChanged(nameof(NewTaskTitle)); }
        }

        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }

        public MainViewModel()
        {
            AddTaskCommand = new RelayCommand(_ => AddTask(), _ => !string.IsNullOrWhiteSpace(NewTaskTitle));
            DeleteTaskCommand = new RelayCommand(task => DeleteTask(task as TaskItem));

            // Sample data so UI isn't empty on launch
            Tasks.Add(new TaskItem { Title = "Buy groceries" });
            Tasks.Add(new TaskItem { Title = "Read C# book", IsCompleted = true });
        }

        private void AddTask()
        {
            Tasks.Add(new TaskItem { Title = NewTaskTitle.Trim() });
            NewTaskTitle = string.Empty;
        }

        private void DeleteTask(TaskItem task)
        {
            if (task != null) Tasks.Remove(task);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}