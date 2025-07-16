using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradingSystem.Core.Models
{
    public class ProblemSpecificRubric
    {
        public string ProblemName { get; set; } = string.Empty;

        // 题目描述，这将是LLM分析的重要上下文
        public string ProblemDescription { get; set; } = "请输入详细的题目要求和描述...";

        // 题目的特殊要求，可以直接作为一条指令给LLM
        public string SpecialRequirements { get; set; } = "请输入本题的特定约束，例如：'必须使用递归'。";

        // 只属于本题的额外评分维度
        public List<Dimension> SpecificDimensions { get; set; } = new List<Dimension>();
    }
}
