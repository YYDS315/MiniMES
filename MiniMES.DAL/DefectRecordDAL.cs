using Dapper;
using Microsoft.Data.SqlClient;
using MiniMES.Model;

namespace MiniMES.DAL
{
    /// <summary>
    /// 不良记录数据访问类
    /// </summary>
    public class DefectRecordDAL
    {
        /// <summary>
        /// 查询所有不良记录，关联查询工单号和不良类型名称
        /// </summary>
        /// <returns>不良记录列表</returns>
        public List<DefectRecord> GetAll()
        {
            const string sql = @"
                SELECT d.*, w.wo_no as WoNo, dt.name as DefectTypeName
                FROM tb_defect_record d
                LEFT JOIN tb_work_order w ON d.wo_id = w.id
                LEFT JOIN tb_defect_type dt ON d.defect_type_id = dt.id
                ORDER BY d.record_time DESC
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Query<DefectRecord>(sql).ToList();
        }

        /// <summary>
        /// 查询指定工单的所有不良记录
        /// </summary>
        /// <param name="woId">工单ID</param>
        /// <returns>不良记录列表</returns>
        public List<DefectRecord> GetByWo(int woId)
        {
            const string sql = @"
                SELECT d.*, w.wo_no as WoNo, dt.name as DefectTypeName
                FROM tb_defect_record d
                LEFT JOIN tb_work_order w ON d.wo_id = w.id
                LEFT JOIN tb_defect_type dt ON d.defect_type_id = dt.id
                WHERE d.wo_id = @WoId
                ORDER BY d.record_time DESC
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Query<DefectRecord>(sql, new { WoId = woId }).ToList();
        }

        /// <summary>
        /// 新增不良记录
        /// </summary>
        /// <param name="rec">不良记录对象</param>
        /// <returns>影响行数</returns>
        public int Insert(DefectRecord rec)
        {
            const string sql = @"
                INSERT INTO tb_defect_record (wo_id, proc_id, defect_type_id, defect_qty, handler, 
                    handle_result, record_time)
                VALUES (@WoId, @ProcId, @DefectTypeId, @DefectQty, @Handler, 
                    @HandleResult, GETDATE())
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, rec);
        }
    }
}