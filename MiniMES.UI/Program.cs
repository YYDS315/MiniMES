using System;
using System.Linq;
using System.Windows.Forms;

// ✅ 命名空间必须是MiniMES.UI，和错误提示的完全一致
namespace MiniMES.UI
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序主入口点
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 1. 必须放在最开头：.NET 8 WinForms强制初始化
            ApplicationConfiguration.Initialize();

            // 2. 全局异常捕获（放初始化之后，启动窗体之前）
            Application.ThreadException += (s, e) =>
                MessageBox.Show("系统错误：" + e.Exception.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                MessageBox.Show("系统致命错误：" + (e.ExceptionObject as Exception)?.Message, "致命错误", MessageBoxButtons.OK, MessageBoxIcon.Error);

            // ========== 你的测试代码 ==========
            /*try
            {
                var matBll = new MiniMES.BLL.MaterialBLL();
                var matList = matBll.GetAll();
                MessageBox.Show(
                    $"✅ 连接成功！\n查到物料数：{matList.Count}\n第一条物料：{matList.First().MatName}",
                    "测试通过"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ 连接失败：\n{ex.Message}\n{ex.InnerException?.Message}");
                return;
            }
            // ===============================================*/

            // 等后面建了FrmMain再放开
            Application.Run(new FrmMain());
        }
    }
}