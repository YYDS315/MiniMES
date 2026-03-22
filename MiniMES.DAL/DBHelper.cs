using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MiniMES.DAL
{
    /// <summary>
    /// 数据库访问帮助类
    /// </summary>
    public static class DBHelper
    {
        // 数据库连接字符串
        private static readonly string ConnStr = @"
        Server=.;
        Database=MiniMES;
        User ID=test;
        Password=123;
        TrustServerCertificate=True;
        ";


        /// <summary>
        /// 获取数据库连接
        /// </summary>
        /// <returns>打开状态的SqlConnection对象</returns>
        public static SqlConnection GetConnection()
        {
            var conn = new SqlConnection(ConnStr);
            conn.Open();
            return conn;
        }
    }

    /// <summary>
    /// 操作日志帮助类
    /// </summary>
    public static class LogHelper
    {
        /// <summary>
        /// 记录操作日志
        /// </summary>
        /// <param name="operation">操作内容</param>
        /// <param name="operatorUser">操作人员，默认admin</param>
        public static void Log(string operation, string operatorUser = "admin")
        {
            const string sql = @"
                INSERT INTO tb_operation_log (operation, create_by, create_time, is_deleted)
                VALUES (@Operation, @CreateBy, GETDATE(), 0)
            ";

            using var conn = DBHelper.GetConnection();
            conn.Execute(sql, new { Operation = operation, CreateBy = operatorUser });
        }

     
        

    }
}
