using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GradingSystem.Core.Models;
using GradingSystem.Core.Services;
using GradingSystem.Wpf.Services;
using System.Collections.ObjectModel;

namespace GradingSystem.Wpf.ViewModels
{
    // 使用 [ObservableObject] 自动实现 INotifyPropertyChanged
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _studentSubmissionsPath = string.Empty;

        [ObservableProperty]
        private string _referenceSolutionsPath = string.Empty;

        [ObservableProperty]
        private string _reportOutputPath = string.Empty;

        [ObservableProperty]
        private object? _currentView; // 用于存放当前要显示的ViewModel

        public ObservableCollection<Problem> DiscoveredProblems { get; } = new();

        public MainViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;
            _currentView = this;
        }


        [RelayCommand]
        private void SelectStudentPath()
        {
            var selectedPath = _dialogService.SelectFolderDialog();
            if (!string.IsNullOrEmpty(selectedPath))
            {
                StudentSubmissionsPath = selectedPath;
            }
        }

        [RelayCommand]
        private void SelectReferencePath()
        {
            var selectedPath = _dialogService.SelectFolderDialog();
            if (!string.IsNullOrEmpty(selectedPath))
            {
                ReferenceSolutionsPath = selectedPath;
                DiscoverProblems();
            }
        }

        [RelayCommand]
        private void SelectReportPath()
        {
            var selectedPath = _dialogService.SelectFolderDialog();
            if (!string.IsNullOrEmpty(selectedPath))
            {
                ReportOutputPath = selectedPath;
            }
        }

        private void DiscoverProblems()
        {
            DiscoveredProblems.Clear();
            var problems = FileService.DiscoverProblems(ReferenceSolutionsPath);
            foreach (var problem in problems)
            {
                DiscoveredProblems.Add(problem);
            }
        }


        partial void OnStudentSubmissionsPathChanged(string value) => GoToConfigCommand.NotifyCanExecuteChanged();
        partial void OnReferenceSolutionsPathChanged(string value) => GoToConfigCommand.NotifyCanExecuteChanged();
        partial void OnReportOutputPathChanged(string value) => GoToConfigCommand.NotifyCanExecuteChanged();


        [RelayCommand(CanExecute = nameof(CanGoToConfig))]
        private void GoToConfig()
        {
            // 验证路径是否都已选择
            if (string.IsNullOrEmpty(StudentSubmissionsPath) ||
                string.IsNullOrEmpty(ReferenceSolutionsPath) ||
                string.IsNullOrEmpty(ReportOutputPath))
            {
                System.Windows.MessageBox.Show("请先选择所有必需的路径！", "提示",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            // 创建新的ViewModel，并切换视图
            CurrentView = new GradingConfigViewModel(this.DiscoveredProblems);
        }

        private bool CanGoToConfig()
        {
            // 当所有三个路径都非空或非空白时，返回true
            return !string.IsNullOrWhiteSpace(StudentSubmissionsPath) &&
                   !string.IsNullOrWhiteSpace(ReferenceSolutionsPath) &&
                   !string.IsNullOrWhiteSpace(ReportOutputPath);
        }
    }
}
