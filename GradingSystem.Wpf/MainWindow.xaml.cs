// GradingSystem.Wpf/MainWindow.xaml.cs
using GradingSystem.Core.Services;
using GradingSystem.Wpf.Services;
using GradingSystem.Wpf.ViewModels;
using System.Windows;

namespace GradingSystem.Wpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 手动创建服务和ViewModel实例，并设置数据上下文
            // 这是一种简单的“Poor Man's Dependency Injection”
            var dialogService = new DialogService();
            DataContext = new MainViewModel(dialogService);
        }
    }
}