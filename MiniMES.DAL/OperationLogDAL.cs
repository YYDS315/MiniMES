using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MiniMES.DAL
{
    /// <summary>
    /// 操作日志数据访问类
    /// </summary>
    public class OperationLogDAL
    {
        /// <summary>
        /// 按日期范围和模块查询操作日志
        /// </summary>
        /// <param name="start">开始日期</param>
        /// <param name="end">结束日期（含当天）</param>
        /// <param name="module">模块名，传"全部"时不过滤</param>
        public DataTable GetList(DateTime start, DateTime end, string module = "全部")
        {
            const string sql = @"
                SELECT
                    id          AS 序号,
                    module      AS 模块,
                    action      AS 操作类型,
                    content     AS 操作内容,
                    operator    AS 操作人,
                    op_time     AS 操作时间
                FROM tb_operation_log
                WHERE op_time >= @Start
                  AND op_time <  @End
                  AND (@Module = N'全部' OR module = @Module)
                ORDER BY id DESC
            ";
            var param = new
            {
                Start = start.Date,
                End = end.Date.AddDays(1),   // 包含结束当天
                Module = module
            };
            using var conn = DBHelper.GetConnection();
            using var reader = conn.ExecuteReader(sql, param);
            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        /// <summary>
        /// 查询最近N条日志（用于快速预览）
        /// </summary>
        public DataTable GetRecent(int topN = 50)
        {
            var sql = $@"
                SELECT TOP {topN}
                    module   AS 模块,
                    action   AS 操作类型,
                    content  AS 操作内容,
                    operator AS 操作人,
                    op_time  AS 操作时间
                FROM tb_operation_log
                ORDER BY id DESC
            ";
            using var conn = DBHelper.GetConnection();
            using var reader = conn.ExecuteReader(sql);
            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        /// <summary>
        /// 获取所有出现过的模块名（用于界面下拉框动态加载）
        /// </summary>
        public List<string> GetModules()
        {
            const string sql = @"
                SELECT DISTINCT module
                FROM tb_operation_log
                WHERE module IS NOT NULL
                ORDER BY module
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Query<string>(sql).ToList();
        }
    }
}