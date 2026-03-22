using Dapper;
using Microsoft.Data.SqlClient;
using MiniMES.Model;

namespace MiniMES.DAL
{
    /// <summary>
    /// 工单工序明细数据访问类
    /// </summary>
    public class WoProcessDAL
    {
        /// <summary>
        /// 查询指定工单的所有工序明细，关联查询工序名称
        /// </summary>
        public List<WoProcess> GetByWoId(int woId)
        {
            const string sql = @"
                SELECT wp.*, p.proc_name AS ProcName
                FROM tb_wo_process wp
                LEFT JOIN tb_process p ON wp.proc_id = p.id
                WHERE wp.wo_id = @WoId
                ORDER BY wp.seq_no ASC
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Query<WoProcess>(sql, new { WoId = woId }).ToList();
        }

        /// <summary>
        /// 批量新增工单工序明细（创建工单时绑定工序路线）
        /// </summary>
        public int InsertBatch(List<WoProcess> list)
        {
            const string sql = @"
                INSERT INTO tb_wo_process
                    (wo_id, proc_id, seq_no, plan_qty, done_qty, defect_qty, status,
                     create_time, create_by, is_deleted)
                VALUES
                    (@WoId, @ProcId, @SeqNo, @PlanQty, 0, 0, 0,
                     GETDATE(), @CreateBy, 0)
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, list);
        }

        /// <summary>
        /// 新增单条工单工序明细
        /// </summary>
        public int Insert(WoProcess wp)
        {
            const string sql = @"
                INSERT INTO tb_wo_process
                    (wo_id, proc_id, seq_no, plan_qty, done_qty, defect_qty, status,
                     create_time, create_by, is_deleted)
                VALUES
                    (@WoId, @ProcId, @SeqNo, @PlanQty, @DoneQty, @DefectQty, @Status,
                     GETDATE(), @CreateBy, 0)
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, wp);
        }

        /// <summary>
        /// 更新工序明细的完工数和不良数（报工时调用）
        /// </summary>
        public int UpdateProgress(int id, int doneQty, int defectQty)
        {
            const string sql = @"
                UPDATE tb_wo_process
                SET done_qty   = done_qty + @DoneQty,
                    defect_qty = defect_qty + @DefectQty
                WHERE id = @Id AND is_deleted = 0
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, new { Id = id, DoneQty = doneQty, DefectQty = defectQty });
        }

        /// <summary>
        /// 更新工序明细状态（0未开始 1进行中 2已完成）
        /// </summary>
        public int UpdateStatus(int id, int newStatus)
        {
            const string sql = @"
                UPDATE tb_wo_process
                SET status = @Status
                WHERE id = @Id AND is_deleted = 0
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, new { Id = id, Status = newStatus });
        }

        /// <summary>
        /// 软删除指定工单的所有工序明细（删除工单时联动）
        /// </summary>
        public int DeleteByWoId(int woId)
        {
            const string sql = @"
                UPDATE tb_wo_process
                SET is_deleted = 1
                WHERE wo_id = @WoId
            ";
            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, new { WoId = woId });
        }
    }
}