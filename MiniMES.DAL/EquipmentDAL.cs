using Dapper;
using Microsoft.Data.SqlClient;
using MiniMES.Model;

namespace MiniMES.DAL
{
    /// <summary>
    /// 设备数据访问类
    /// </summary>
    public class EquipmentDAL
    {
        /// <summary>
        /// 查询所有未删除的设备，按ID倒序
        /// </summary>
        /// <returns>设备列表</returns>
        public List<Equipment> GetAll()
        {
            const string sql = @"
                SELECT * FROM tb_equipment 
                WHERE is_deleted = 0 
                ORDER BY id DESC
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Query<Equipment>(sql).ToList();
        }

        /// <summary>
        /// 查询所有正常使用的设备（status=1）
        /// </summary>
        /// <returns>可用设备列表</returns>
        public List<Equipment> GetActive()
        {
            const string sql = @"
                SELECT * FROM tb_equipment 
                WHERE is_deleted = 0 AND status = 1
                ORDER BY id DESC
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Query<Equipment>(sql).ToList();
        }

        /// <summary>
        /// 新增设备
        /// </summary>
        /// <param name="e">设备对象</param>
        /// <returns>影响行数</returns>
        public int Insert(Equipment e)
        {
            const string sql = @"
                INSERT INTO tb_equipment (eq_code, eq_name, line_name, status, create_time, create_by, is_deleted)
                VALUES (@EqCode, @EqName, @LineName, @Status, GETDATE(), @CreateBy, 0)
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, e);
        }

        /// <summary>
        /// 更新设备信息
        /// </summary>
        /// <param name="e">设备对象</param>
        /// <returns>影响行数</returns>
        public int Update(Equipment e)
        {
            const string sql = @"
                UPDATE tb_equipment 
                SET eq_code = @EqCode, eq_name = @EqName, line_name = @LineName, status = @Status
                WHERE id = @Id AND is_deleted = 0
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, e);
        }

        /// <summary>
        /// 软删除设备
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <returns>影响行数</returns>
        public int Delete(int id)
        {
            const string sql = @"
                UPDATE tb_equipment 
                SET is_deleted = 1 
                WHERE id = @Id
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, new { Id = id });
        }

        /// <summary>
        /// 按关键字搜索设备（编码/名称模糊查）
        /// </summary>
        /// <param name="kw">搜索关键字</param>
        /// <returns>设备列表</returns>
        public List<Equipment> Search(string kw)
        {
            const string sql = @"
                SELECT * FROM tb_equipment 
                WHERE is_deleted = 0 
                  AND (eq_code LIKE @Kw OR eq_name LIKE @Kw)
                ORDER BY id DESC
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Query<Equipment>(sql, new { Kw = $"%{kw}%" }).ToList();
        }
    }
}