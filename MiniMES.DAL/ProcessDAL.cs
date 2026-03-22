using Dapper;
using Microsoft.Data.SqlClient;
using MiniMES.Model;

namespace MiniMES.DAL
{
    /// <summary>
    /// 工序数据访问类
    /// </summary>
    public class ProcessDAL
    {
        /// <summary>
        /// 查询所有未删除的工序，按ID倒序
        /// </summary>
        /// <returns>工序列表</returns>
        public List<Process> GetAll()
        {
            const string sql = @"
                SELECT * FROM tb_process 
                WHERE is_deleted = 0 
                ORDER BY id DESC
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Query<Process>(sql).ToList();
        }

        /// <summary>
        /// 按工序编码或名称模糊查询
        /// </summary>
        /// <param name="keyword">查询关键字</param>
        /// <returns>匹配的工序列表</returns>
        public List<Process> Search(string keyword)
        {
            const string sql = @"
                SELECT * FROM tb_process 
                WHERE is_deleted = 0 
                  AND (proc_code LIKE @Keyword OR proc_name LIKE @Keyword)
                ORDER BY id DESC
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Query<Process>(sql, new { Keyword = $"%{keyword}%" }).ToList();
        }

        /// <summary>
        /// 新增工序
        /// </summary>
        /// <param name="p">工序对象</param>
        /// <returns>影响行数</returns>
        public int Insert(Process p)
        {
            const string sql = @"
                INSERT INTO tb_process (proc_code, proc_name, std_time, create_time, create_by, is_deleted)
                VALUES (@ProcCode, @ProcName, @StdTime, GETDATE(), @CreateBy, 0)
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, p);
        }

        /// <summary>
        /// 更新工序信息
        /// </summary>
        /// <param name="p">工序对象</param>
        /// <returns>影响行数</returns>
        public int Update(Process p)
        {
            const string sql = @"
                UPDATE tb_process 
                SET proc_code = @ProcCode, proc_name = @ProcName, std_time = @StdTime
                WHERE id = @Id AND is_deleted = 0
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, p);
        }

        /// <summary>
        /// 软删除工序
        /// </summary>
        /// <param name="id">工序ID</param>
        /// <returns>影响行数</returns>
        public int Delete(int id)
        {
            const string sql = @"
                UPDATE tb_process 
                SET is_deleted = 1 
                WHERE id = @Id
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, new { Id = id });
        }

        /// <summary>
        /// 检查工序编码是否已存在
        /// </summary>
        /// <param name="code">工序编码</param>
        /// <param name="excludeId">排除的ID（修改时用）</param>
        /// <returns>是否存在</returns>
        public bool CodeExists(string code, int excludeId = 0)
        {
            const string sql = @"
                SELECT COUNT(1) FROM tb_process 
                WHERE proc_code = @Code 
                  AND is_deleted = 0 
                  AND id != @ExcludeId
            ";

            using var conn = DBHelper.GetConnection();
            var count = conn.ExecuteScalar<int>(sql, new { Code = code, ExcludeId = excludeId });
            return count > 0;
        }
    }
}