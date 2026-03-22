using MiniMES.DAL;

namespace MiniMES.BLL
{
    /// <summary>
    /// 业务层日志帮助类
    /// </summary>
    public static class LogHelper
    {
        /// <summary>
        /// 记录操作日志
        /// </summary>
        /// <param name="module">模块名称</param>
        /// <param name="action">操作动作</param>
        /// <param name="content">操作内容</param>
        public static void Log(string module, string action, string content)
        {
            try
            {
                var logContent = $"[{module}] {action}: {content}";
                DAL.LogHelper.Log(logContent, "admin");
            }
            catch
            {
                // 日志写入失败不影响主业务流程
            }
        }
    }
}