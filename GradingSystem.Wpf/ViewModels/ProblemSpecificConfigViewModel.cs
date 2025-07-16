// GradingSystem.Wpf/ViewModels/GradingConfigViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GradingSystem.Core.Models;
using System.Collections.ObjectModel;
using System.Text.Json; // 用于序列化
using System.IO;

namespace GradingSystem.Wpf.ViewModels
{
    // ... (ConfigurableProblemViewModel 和 Dimension 保持不变或做微调) ...
    // 我们把之前的 ConfigurableProblemViewModel 改名为 ProblemSpecificConfigViewModel，使其语义更清晰
    public partial class ProblemSpecificConfigViewModel : ObservableObject
    {
        [ObservableProperty] private string _problemName;
        [ObservableProperty] private string _problemDescription;
        [ObservableProperty] private string _specialRequirements;
        public ObservableCollection<Dimension> SpecificDimensions { get; } = new();

        public ProblemSpecificConfigViewModel(string problemName) => _problemName = problemName;
    }

    public partial class GradingConfigViewModel : ObservableObject
    {
        // 通用策略部分
        public ObservableCollection<Dimension> GeneralDimensions { get; } = new();

        // 特定策略部分
        public ObservableCollection<ProblemSpecificConfigViewModel> ProblemsToConfigure { get; } = new();

        [ObservableProperty]
        private ProblemSpecificConfigViewModel? _selectedProblem;

        // 文件路径常量
        private const string GeneralRubricFileName = "general_rubric.json";

        public GradingConfigViewModel(ObservableCollection<Problem> discoveredProblems)
        {
            LoadGeneralRubric(); // 启动时加载通用策略

            foreach (var problem in discoveredProblems)
            {
                ProblemsToConfigure.Add(new ProblemSpecificConfigViewModel(problem.Name));
            }
            SelectedProblem = ProblemsToConfigure.FirstOrDefault();
        }

        #region 通用策略命令
        [RelayCommand]
        private void AddGeneralDimension() => GeneralDimensions.Add(new Dimension());

        [RelayCommand]
        private void RemoveGeneralDimension(Dimension? dimension)
        {
            if (dimension != null) GeneralDimensions.Remove(dimension);
        }

        [RelayCommand]
        private void SaveGeneralRubric()
        {
            var generalRubric = new GeneralRubric { Dimensions = this.GeneralDimensions.ToList() };
            var json = JsonSerializer.Serialize(generalRubric, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(GeneralRubricFileName, json);
            System.Windows.MessageBox.Show("通用策略已保存！", "成功");
        }

        private void LoadGeneralRubric()
        {
            GeneralDimensions.Clear();
            if (File.Exists(GeneralRubricFileName))
            {
                var json = File.ReadAllText(GeneralRubricFileName);
                var generalRubric = JsonSerializer.Deserialize<GeneralRubric>(json);
                if (generalRubric?.Dimensions != null)
                {
                    foreach (var dim in generalRubric.Dimensions)
                    {
                        GeneralDimensions.Add(dim);
                    }
                }
            }
            // 如果文件不存在或内容为空，添加一个默认的
            if (GeneralDimensions.Count == 0)
            {
                GeneralDimensions.Add(new Dimension { Name = "代码可读性", MaxScore = 15, Description = "评估代码命名、格式和结构是否清晰。" });
            }
        }
        #endregion

        #region 特定策略命令
        [RelayCommand]
        private void AddSpecificDimension()
        {
            SelectedProblem?.SpecificDimensions.Add(new Dimension { Name = "新特定维度" });
        }

        [RelayCommand]
        private void RemoveSpecificDimension(Dimension? dimension)
        {
            if (SelectedProblem != null && dimension != null)
            {
                SelectedProblem.SpecificDimensions.Remove(dimension);
            }
        }
        #endregion

        [RelayCommand]
        private void StartGrading()
        {
            // TODO: 在这里实现最终的批改逻辑
            // 1. 获取通用策略
            var generalRubric = new GeneralRubric { Dimensions = this.GeneralDimensions.ToList() };

            // 2. 获取所有题目的特定策略
            var specificRubrics = ProblemsToConfigure.Select(p => new ProblemSpecificRubric
            {
                ProblemName = p.ProblemName,
                ProblemDescription = p.ProblemDescription,
                SpecialRequirements = p.SpecialRequirements,
                SpecificDimensions = p.SpecificDimensions.ToList()
            }).ToList();

            // 3. 将这两部分策略传递给批改引擎
            System.Windows.MessageBox.Show("即将开始批改！(功能待实现)");
        }
    }
}