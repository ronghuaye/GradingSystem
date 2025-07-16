// GradingSystem.Core/Models/Problem.cs
namespace GradingSystem.Core.Models
{
    /// <summary>
    /// 参考代码解决方案
    /// </summary>
    public class Problem(string name, string path)
    {
        public string Name { get; set; } = name;//题目名称
        public string Path { get; set; } = path;//题目参考代码的路径


    }
}