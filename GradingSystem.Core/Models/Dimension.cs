using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradingSystem.Core.Models
{
    public class Dimension
    {
        public string Name { get; set; } = "新维度";
        public int MaxScore { get; set; } = 10;
        public string Description { get; set; } = "请输入对此维度的评估要求...";
    }
}
