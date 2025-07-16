// GradingSystem.Core/Services/FileService.cs
using GradingSystem.Core.Models;

namespace GradingSystem.Core.Services
{
    public class FileService
    {
        /// <summary>
        /// 获取参考代码
        /// </summary>
        /// <param name="referenceSolutionsPath"></param>
        /// <returns></returns>
        public static List<Problem> DiscoverProblems(string referenceSolutionsPath)
        {
            if (!Directory.Exists(referenceSolutionsPath))
            {
                // 可以抛出异常或返回空列表
                return new List<Problem>();
            }

            // 获取参考答案目录下的所有子目录，每个子目录代表一个题目
            var problemDirectories = Directory.GetDirectories(referenceSolutionsPath);

            return problemDirectories
                .Where(dir =>
                { 
                    var dirInfo = new DirectoryInfo(dir);
                    return !dirInfo.Attributes.HasFlag(FileAttributes.Hidden) || !dirInfo.Name.StartsWith(".");

                }).Select(dir => new Problem(Path.GetFileName(dir), dir))
                .ToList();
        }
    }
}