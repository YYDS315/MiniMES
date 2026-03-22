using Dapper;
using Microsoft.Data.SqlClient;
using MiniMES.Model;

namespace MiniMES.DAL
{
    /// <summary>
    /// 不良类型数据访问类
    /// </summary>
    public class DefectTypeDAL
    {
        /// <summary>
        /// 查询所有未删除的不良类型，按ID正序（展示时保持录入顺序）
        /// </summary>
        public List<DefectType> GetAll()
        {
            const string sql = @"
                SELECT * FROM tb_defect_type
                WHERE is_deleted = 0
                ORDER BY id ASC
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Query<DefectType>(sql).ToList();
        }

        /// <summary>
        /// 按编码或名称模糊查询
        /// </summary>
        public List<DefectType> Search(string keyword)
        {
            const string sql = @"
                SELECT * FROM tb_defect_type
                WHERE is_deleted = 0
                  AND (code LIKE @Keyword OR name LIKE @Keyword)
                ORDER BY id ASC
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Query<DefectType>(sql,
                new { Keyword = $"%{keyword}%" }).ToList();
        }

        /// <summary>
        /// 新增不良类型
        /// </summary>
        public int Insert(DefectType dt)
        {
            const string sql = @"
                INSERT INTO tb_defect_type (code, name, create_time, is_deleted)
                VALUES (@Code, @Name, GETDATE(), 0)
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, dt);
        }

        /// <summary>
        /// 更新不良类型
        /// </summary>
        public int Update(DefectType dt)
        {
            const string sql = @"
                UPDATE tb_defect_type
                SET code = @Code, name = @Name
                WHERE id = @Id AND is_deleted = 0
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, dt);
        }

        /// <summary>
        /// 软删除
        /// </summary>
        public int Delete(int id)
        {
            const string sql = @"
                UPDATE tb_defect_type
                SET is_deleted = 1
                WHERE id = @Id
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, new { Id = id });
        }

        /// <summary>
        /// 检查编码是否已存在（新增时传 excludeId=0，编辑时传自身Id）
        /// </summary>
        public bool CodeExists(string code, int excludeId = 0)
        {
            const string sql = @"
                SELECT COUNT(1) FROM tb_defect_type
                WHERE code = @Code
                  AND is_deleted = 0
                  AND id != @ExcludeId
            ";
            using var conn = DBHelper.GetConnection();
            return conn.ExecuteScalar<int>(sql,
                new { Code = code, ExcludeId = excludeId }) > 0;
        }
    }
}