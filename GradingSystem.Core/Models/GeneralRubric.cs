using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradingSystem.Core.Models
{
    public class GeneralRubric
    {
        public List<Dimension> Dimensions { get; set; } = new List<Dimension>();

        public GeneralRubric()
        {
            // 可以在此提供一些默认的通用维度
            Dimensions.Add(new Dimension { Name = "代码可读性", MaxScore = 15, Description = "评估代码命名、格式和结构是否清晰。" });
            Dimensions.Add(new Dimension { Name = "注释质量", MaxScore = 10, Description = "评估注释是否有效，是否解释了代码意图。" });
        }
    }
}
