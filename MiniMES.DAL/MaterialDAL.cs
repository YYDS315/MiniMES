using Dapper;
using Microsoft.Data.SqlClient;
using MiniMES.Model;

namespace MiniMES.DAL
{
    /// <summary>
    /// 物料数据访问类
    /// </summary>
    public class MaterialDAL
    {
        /// <summary>
        /// 查询所有未删除的物料，按ID倒序
        /// </summary>
        /// <returns>物料列表</returns>
        public List<Material> GetAll()
        {
            const string sql = @"
                SELECT * FROM tb_material 
                WHERE is_deleted = 0 
                ORDER BY id DESC
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Query<Material>(sql).ToList();
        }

        /// <summary>
        /// 按物料编码或名称模糊查询
        /// </summary>
        /// <param name="keyword">查询关键字</param>
        /// <returns>匹配的物料列表</returns>
        public List<Material> Search(string keyword)
        {
            const string sql = @"
                SELECT * FROM tb_material 
                WHERE is_deleted = 0 
                  AND (mat_code LIKE @Keyword OR mat_name LIKE @Keyword)
                ORDER BY id DESC
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Query<Material>(sql, new { Keyword = $"%{keyword}%" }).ToList();
        }

        /// <summary>
        /// 新增物料
        /// </summary>
        /// <param name="m">物料对象</param>
        /// <returns>影响行数</returns>
        public int Insert(Material m)
        {
            const string sql = @"
                INSERT INTO tb_material (mat_code, mat_name, spec, unit, create_time, create_by, is_deleted)
                VALUES (@MatCode, @MatName, @Spec, @Unit, GETDATE(), @CreateBy, 0)
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, m);
        }

        /// <summary>
        /// 更新物料信息
        /// </summary>
        /// <param name="m">物料对象</param>
        /// <returns>影响行数</returns>
        public int Update(Material m)
        {
            const string sql = @"
                UPDATE tb_material 
                SET mat_code = @MatCode, mat_name = @MatName, spec = @Spec, unit = @Unit
                WHERE id = @Id AND is_deleted = 0
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, m);
        }

        /// <summary>
        /// 软删除物料
        /// </summary>
        /// <param name="id">物料ID</param>
        /// <returns>影响行数</returns>
        public int Delete(int id)
        {
            const string sql = @"
                UPDATE tb_material 
                SET is_deleted = 1 
                WHERE id = @Id
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, new { Id = id });
        }

        /// <summary>
        /// 检查物料编码是否已存在
        /// </summary>
        /// <param name="code">物料编码</param>
        /// <param name="excludeId">排除的ID（修改时用）</param>
        /// <returns>是否存在</returns>
        public bool CodeExists(string code, int excludeId = 0)
        {
            const string sql = @"
                SELECT COUNT(1) FROM tb_material 
                WHERE mat_code = @Code 
                  AND is_deleted = 0 
                  AND id != @ExcludeId
            ";

            using var conn = DBHelper.GetConnection();
            var count = conn.ExecuteScalar<int>(sql, new { Code = code, ExcludeId = excludeId });
            return count > 0;
        }
    }
}