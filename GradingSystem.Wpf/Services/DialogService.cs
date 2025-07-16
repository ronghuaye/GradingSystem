
using Microsoft.WindowsAPICodePack.Dialogs;

namespace GradingSystem.Wpf.Services
{
    public class DialogService : IDialogService
    {
        public string? SelectFolderDialog()
        {
            // 创建一个 CommonOpenFileDialog 实例
            var dialog = new CommonOpenFileDialog
            {
                // 设置为文件夹选择模式
                IsFolderPicker = true,
                Title = "请选择一个文件夹"
            };

            // 显示对话框
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                // 返回选中的文件夹路径
                return dialog.FileName;
            }

            return null; // 用户取消
        }
    }
}
