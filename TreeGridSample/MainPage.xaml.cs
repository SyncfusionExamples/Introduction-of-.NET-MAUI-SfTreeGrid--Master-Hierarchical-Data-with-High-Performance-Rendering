using System.Collections.ObjectModel;
using System.ComponentModel;

namespace TreeGridSample
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
    }
    public class ProjectTask
    {
        public int TaskID { get; set; }
        public int? ParentID { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Progress { get; set; }
        public bool IsCompleted { get; set; }

    }
    public class TaskViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<ProjectTask> _tasks = new ObservableCollection<ProjectTask>();

        public ObservableCollection<ProjectTask> Tasks
        {
            get => _tasks;
            set
            {
                _tasks = value;
                OnPropertyChanged(nameof(Tasks));
            }
        }

        public TaskViewModel()
        {
            Tasks = new ObservableCollection<ProjectTask>
            {
                new ProjectTask { TaskID = 1, ParentID = -1, Title = "Project Initiation", StartDate = new DateTime(2025, 1, 1), EndDate = new DateTime(2025, 1, 15), Progress = 100, IsCompleted = true },
                new ProjectTask { TaskID = 2, ParentID = 1, Title = "Feasibility Analysis", StartDate = new DateTime(2025, 1, 2), EndDate = new DateTime(2025, 1, 7), Progress = 100, IsCompleted = true },
                new ProjectTask { TaskID = 3, ParentID = 1, Title = "Architecture Design", StartDate = new DateTime(2025, 1, 8), EndDate = new DateTime(2025, 1, 15), Progress = 100, IsCompleted = true },

                new ProjectTask { TaskID = 4, ParentID = -1, Title = "Core Development", StartDate = new DateTime(2025, 1, 16), EndDate = new DateTime(2025, 3, 31), Progress = 65, IsCompleted = false },
                new ProjectTask { TaskID = 5, ParentID = 4, Title = "Backend API Framework", StartDate = new DateTime(2025, 1, 16), EndDate = new DateTime(2025, 2, 20), Progress = 90, IsCompleted = false },
                new ProjectTask { TaskID = 6, ParentID = 4, Title = "Mobile Client UI", StartDate = new DateTime(2025, 2, 1), EndDate = new DateTime(2025, 3, 25), Progress = 50, IsCompleted = false },
                new ProjectTask { TaskID = 7, ParentID = 6, Title = "Authentication Flows", StartDate = new DateTime(2025, 2, 1), EndDate = new DateTime(2025, 2, 14), Progress = 100, IsCompleted = true },
                new ProjectTask { TaskID = 8, ParentID = 6, Title = "Dashboard & Analytics", StartDate = new DateTime(2025, 2, 15), EndDate = new DateTime(2025, 3, 25), Progress = 20, IsCompleted = false }
            };

        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
