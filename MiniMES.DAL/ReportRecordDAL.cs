using Dapper;
using Microsoft.Data.SqlClient;
using MiniMES.Model;
using System.Data;

namespace MiniMES.DAL
{
    /// <summary>
    /// 过站报工记录数据访问类
    /// </summary>
    public class ReportRecordDAL
    {
        /// <summary>
        /// 查询指定工单的所有报工记录，关联查询工单编号、工序名称、设备名称
        /// </summary>
        /// <param name="woId">工单ID</param>
        /// <returns>报工记录列表</returns>
        public List<ReportRecord> GetByWo(int woId)
        {
            const string sql = @"
                SELECT r.*, w.wo_no as WoNo, p.proc_name as ProcName, e.eq_name as EqName
                FROM tb_report_record r
                LEFT JOIN tb_work_order w ON r.wo_id = w.id
                LEFT JOIN tb_process p ON r.proc_id = p.id
                LEFT JOIN tb_equipment e ON r.eq_id = e.id
                WHERE r.wo_id = @WoId
                ORDER BY r.report_time DESC
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Query<ReportRecord>(sql, new { WoId = woId }).ToList();
        }

        /// <summary>
        /// 按日期范围统计每日生产日报
        /// </summary>
        /// <param name="start">开始日期</param>
        /// <param name="end">结束日期</param>
        /// <returns>统计结果DataTable</returns>
        public DataTable GetDailyReport(DateTime start, DateTime end)
        {
            const string sql = @"
                SELECT 
                    CONVERT(VARCHAR(10), report_time, 23) AS 生产日,
                    SUM(done_qty) AS 总完工数,
                    SUM(defect_qty) AS 不良数,
                    SUM(good_qty) AS 良品数,
                    CASE WHEN SUM(done_qty) > 0 THEN 
                        ROUND(SUM(good_qty)*100.0/SUM(done_qty), 1) 
                    ELSE 0 END AS 良品率
                FROM tb_report_record
                WHERE report_time >= @Start 
                  AND report_time < DATEADD(day, 1, @End)
                GROUP BY CONVERT(VARCHAR(10), report_time, 23)
                ORDER BY 生产日
            ";

            using var conn = DBHelper.GetConnection();
            using var reader = conn.ExecuteReader(sql, new { Start = start.Date, End = end.Date });
            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        /// <summary>
        /// 新增报工记录（事务处理，同步更新工单完工数量）
        /// </summary>
        /// <param name="rec">报工记录对象</param>
        /// <returns>是否成功</returns>
        public bool Insert(ReportRecord rec)
        {
            using var conn = DBHelper.GetConnection();
            using var tran = conn.BeginTransaction();

            try
            {
                // 1. 插入报工记录
                const string insertSql = @"
                    INSERT INTO tb_report_record (wo_id, proc_id, eq_id, done_qty, defect_qty, 
                        operator, report_time, remark)
                    VALUES (@WoId, @ProcId, @EqId, @DoneQty, @DefectQty, 
                        @Operator, GETDATE(), @Remark)
                ";
                conn.Execute(insertSql, rec, tran);

                // 2. 更新工单完工数量
                const string updateSql = @"
                    UPDATE tb_work_order 
                    SET complete_qty = complete_qty + @DoneQty
                    WHERE id = @WoId AND is_deleted = 0
                ";
                conn.Execute(updateSql, new { rec.WoId, rec.DoneQty }, tran);

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}