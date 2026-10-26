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
        public string Priority { get; set; } = string.Empty;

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
                new ProjectTask { TaskID = 1001, ParentID = -1, Title = "Project Initiation", StartDate = new DateTime(2025, 10, 1), EndDate = new DateTime(2026, 1, 15), Progress = 100, IsCompleted = true, Priority = "High" },
                new ProjectTask { TaskID = 1002, ParentID = 1001, Title = "Requirements Gathering", StartDate = new DateTime(2025, 10, 1), EndDate = new DateTime(2026, 1, 5), Progress = 100, IsCompleted = true, Priority = "High" },
                new ProjectTask { TaskID = 1003, ParentID = 1001, Title = "Feasibility Analysis", StartDate = new DateTime(2025, 10, 15), EndDate = new DateTime(2026, 1, 10), Progress = 100, IsCompleted = true, Priority = "Medium" },
                new ProjectTask { TaskID = 1004, ParentID = 1001, Title = "Architecture Design", StartDate = new DateTime(2025, 11, 1), EndDate = new DateTime(2026, 1, 15), Progress = 100, IsCompleted = true, Priority = "High" },

                new ProjectTask { TaskID = 1010, ParentID = -1, Title = "Core Development", StartDate = new DateTime(2025, 11, 1), EndDate = new DateTime(2026, 4, 30), Progress = 70, IsCompleted = false, Priority = "High" },
                new ProjectTask { TaskID = 1011, ParentID = 1010, Title = "Backend API Framework", StartDate = new DateTime(2025, 11, 1), EndDate = new DateTime(2026, 2, 20), Progress = 100, IsCompleted = true, Priority = "High" },
                new ProjectTask { TaskID = 1012, ParentID = 1010, Title = "Database Design", StartDate = new DateTime(2025, 11, 10), EndDate = new DateTime(2026, 2, 10), Progress = 100, IsCompleted = true, Priority = "High" },
                new ProjectTask { TaskID = 1013, ParentID = 1010, Title = "Business Logic Layer", StartDate = new DateTime(2025, 12, 1), EndDate = new DateTime(2026, 3, 15), Progress = 80, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1014, ParentID = 1010, Title = "API Security", StartDate = new DateTime(2025, 12, 10), EndDate = new DateTime(2026, 3, 31), Progress = 60, IsCompleted = false, Priority = "High" },

                new ProjectTask { TaskID = 1020, ParentID = -1, Title = "Mobile Application", StartDate = new DateTime(2025, 11, 15), EndDate = new DateTime(2026, 5, 31), Progress = 55, IsCompleted = false, Priority = "High" },
                new ProjectTask { TaskID = 1021, ParentID = 1020, Title = "Authentication Flows", StartDate = new DateTime(2025, 11, 15), EndDate = new DateTime(2026, 2, 15), Progress = 100, IsCompleted = true, Priority = "High" },
                new ProjectTask { TaskID = 1022, ParentID = 1020, Title = "Dashboard UI", StartDate = new DateTime(2025, 12, 1), EndDate = new DateTime(2026, 3, 20), Progress = 75, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1023, ParentID = 1020, Title = "Analytics Module", StartDate = new DateTime(2025, 12, 15), EndDate = new DateTime(2026, 4, 10), Progress = 40, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1024, ParentID = 1020, Title = "Offline Synchronization", StartDate = new DateTime(2025, 12, 20), EndDate = new DateTime(2026, 5, 15), Progress = 20, IsCompleted = false, Priority = "Low" },

                new ProjectTask { TaskID = 1030, ParentID = -1, Title = "Testing & QA", StartDate = new DateTime(2025, 12, 1), EndDate = new DateTime(2026, 7, 15), Progress = 25, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1031, ParentID = 1030, Title = "Unit Testing", StartDate = new DateTime(2025, 12, 1), EndDate = new DateTime(2026, 5, 31), Progress = 80, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1032, ParentID = 1030, Title = "Integration Testing", StartDate = new DateTime(2025, 12, 15), EndDate = new DateTime(2026, 6, 20), Progress = 30, IsCompleted = false, Priority = "High" },
                new ProjectTask { TaskID = 1033, ParentID = 1030, Title = "Performance Testing", StartDate = new DateTime(2025, 12, 20), EndDate = new DateTime(2026, 6, 30), Progress = 15, IsCompleted = false, Priority = "Medium" },

                new ProjectTask { TaskID = 1040, ParentID = -1, Title = "Release & Deployment", StartDate = new DateTime(2025, 12, 15), EndDate = new DateTime(2026, 8, 31), Progress = 0, IsCompleted = false, Priority = "High" },
                new ProjectTask { TaskID = 1041, ParentID = 1040, Title = "Production Deployment", StartDate = new DateTime(2025, 12, 15), EndDate = new DateTime(2026, 8, 15), Progress = 0, IsCompleted = false, Priority = "High" },
                new ProjectTask { TaskID = 1042, ParentID = 1040, Title = "Post-Release Support", StartDate = new DateTime(2025, 12, 20), EndDate = new DateTime(2026, 8, 31), Progress = 0, IsCompleted = false, Priority = "Medium" },

                new ProjectTask { TaskID = 1050, ParentID = -1, Title = "Documentation", StartDate = new DateTime(2025, 10, 15), EndDate = new DateTime(2026, 6, 30), Progress = 40, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1051, ParentID = 1050, Title = "Technical Documentation", StartDate = new DateTime(2025, 10, 15), EndDate = new DateTime(2026, 3, 31), Progress = 60, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1052, ParentID = 1050, Title = "API Documentation", StartDate = new DateTime(2025, 11, 1), EndDate = new DateTime(2026, 4, 15), Progress = 50, IsCompleted = false, Priority = "High" },
                new ProjectTask { TaskID = 1053, ParentID = 1050, Title = "User Guide", StartDate = new DateTime(2025, 12, 1), EndDate = new DateTime(2026, 5, 31), Progress = 30, IsCompleted = false, Priority = "Low" },
                new ProjectTask { TaskID = 1054, ParentID = 1050, Title = "Knowledge Base Articles", StartDate = new DateTime(2025, 12, 15), EndDate = new DateTime(2026, 6, 30), Progress = 20, IsCompleted = false, Priority = "Low" },

                new ProjectTask { TaskID = 1060, ParentID = -1, Title = "DevOps & Infrastructure", StartDate = new DateTime(2025, 10, 1), EndDate = new DateTime(2026, 5, 31), Progress = 55, IsCompleted = false, Priority = "High" },
                new ProjectTask { TaskID = 1061, ParentID = 1060, Title = "CI/CD Pipeline Setup", StartDate = new DateTime(2025, 10, 1), EndDate = new DateTime(2026, 2, 15), Progress = 100, IsCompleted = true, Priority = "High" },
                new ProjectTask { TaskID = 1062, ParentID = 1060, Title = "Cloud Infrastructure", StartDate = new DateTime(2025, 10, 20), EndDate = new DateTime(2026, 3, 31), Progress = 75, IsCompleted = false, Priority = "High" },
                new ProjectTask { TaskID = 1063, ParentID = 1060, Title = "Containerization", StartDate = new DateTime(2025, 11, 15), EndDate = new DateTime(2026, 4, 15), Progress = 45, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1064, ParentID = 1060, Title = "Monitoring & Logging", StartDate = new DateTime(2025, 12, 1), EndDate = new DateTime(2026, 5, 31), Progress = 25, IsCompleted = false, Priority = "Medium" },

                new ProjectTask { TaskID = 1070, ParentID = -1, Title = "Security & Compliance", StartDate = new DateTime(2025, 10, 15), EndDate = new DateTime(2026, 7, 31), Progress = 35, IsCompleted = false, Priority = "High" },
                new ProjectTask { TaskID = 1071, ParentID = 1070, Title = "Vulnerability Assessment", StartDate = new DateTime(2025, 10, 15), EndDate = new DateTime(2026, 2, 28), Progress = 100, IsCompleted = true, Priority = "High" },
                new ProjectTask { TaskID = 1072, ParentID = 1070, Title = "Penetration Testing", StartDate = new DateTime(2025, 11, 1), EndDate = new DateTime(2026, 4, 30), Progress = 55, IsCompleted = false, Priority = "High" },
                new ProjectTask { TaskID = 1073, ParentID = 1070, Title = "Compliance Review", StartDate = new DateTime(2025, 12, 1), EndDate = new DateTime(2026, 6, 15), Progress = 30, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1074, ParentID = 1070, Title = "Risk Assessment", StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 7, 31), Progress = 10, IsCompleted = false, Priority = "Medium" },

                new ProjectTask { TaskID = 1080, ParentID = -1, Title = "Training & Adoption", StartDate = new DateTime(2025, 11, 1), EndDate = new DateTime(2026, 8, 31), Progress = 15, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1081, ParentID = 1080, Title = "Training Materials", StartDate = new DateTime(2025, 11, 15), EndDate = new DateTime(2026, 4, 30), Progress = 50, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1082, ParentID = 1080, Title = "Internal Workshops", StartDate = new DateTime(2025, 12, 1), EndDate = new DateTime(2026, 5, 31), Progress = 20, IsCompleted = false, Priority = "Low" },
                new ProjectTask { TaskID = 1083, ParentID = 1080, Title = "User Onboarding", StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 7, 15), Progress = 10, IsCompleted = false, Priority = "Medium" },
                new ProjectTask { TaskID = 1084, ParentID = 1080, Title = "Feedback Collection", StartDate = new DateTime(2026, 2, 1), EndDate = new DateTime(2026, 8, 31), Progress = 0, IsCompleted = false, Priority = "Low" }
            };

        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
