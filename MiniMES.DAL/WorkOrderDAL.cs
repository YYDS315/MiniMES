using Dapper;
using Microsoft.Data.SqlClient;
using MiniMES.Model;
using System.Data;

namespace MiniMES.DAL
{
    /// <summary>
    /// 生产工单数据访问类
    /// </summary>
    public class WorkOrderDAL
    {
        /// <summary>
        /// 查询所有工单，关联查询物料名称
        /// </summary>
        /// <param name="keyword">工单编号模糊查询关键字</param>
        /// <param name="status">工单状态，-1表示不过滤</param>
        /// <returns>工单列表</returns>
        public List<WorkOrder> GetAll(string keyword = "", int status = -1)
        {
            var sql = @"
                SELECT w.*, m.mat_name as MatName 
                FROM tb_work_order w
                LEFT JOIN tb_material m ON w.mat_id = m.id
                WHERE w.is_deleted = 0
            ";

            var parameters = new DynamicParameters();

            if (!string.IsNullOrEmpty(keyword))
            {
                sql += " AND w.wo_no LIKE @Keyword";
                parameters.Add("@Keyword", $"%{keyword}%");
            }

            if (status != -1)
            {
                sql += " AND w.status = @Status";
                parameters.Add("@Status", status);
            }

            sql += " ORDER BY w.id DESC";

            using var conn = DBHelper.GetConnection();
            return conn.Query<WorkOrder>(sql, parameters).ToList();
        }

        /// <summary>
        /// 新增工单
        /// </summary>
        /// <param name="wo">工单对象</param>
        /// <returns>影响行数</returns>
        public int Insert(WorkOrder wo)
        {
            const string sql = @"
                INSERT INTO tb_work_order (wo_no, mat_id, plan_qty, complete_qty, status, 
                    plan_start, plan_end, actual_start, actual_end, remark, 
                    create_time, create_by, is_deleted)
                VALUES (@WoNo, @MatId, @PlanQty, 0, 0, 
                    @PlanStart, @PlanEnd, @ActualStart, @ActualEnd, @Remark, 
                    GETDATE(), @CreateBy, 0)
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, wo);
        }

        /// <summary>
        /// 更新工单状态
        /// </summary>
        /// <param name="id">工单ID</param>
        /// <param name="newStatus">新状态值</param>
        /// <returns>影响行数</returns>
        public int UpdateStatus(int id, int newStatus)
        {
            const string sql = @"
                UPDATE tb_work_order 
                SET status = @NewStatus 
                WHERE id = @Id AND is_deleted = 0
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, new { Id = id, NewStatus = newStatus });
        }

        /// <summary>
        /// 软删除工单
        /// </summary>
        /// <param name="id">工单ID</param>
        /// <returns>影响行数</returns>
        public int Delete(int id)
        {
            const string sql = @"
                UPDATE tb_work_order 
                SET is_deleted = 1 
                WHERE id = @Id
            ";

            using var conn = DBHelper.GetConnection();
            return conn.Execute(sql, new { Id = id });
        }

        /// <summary>
        /// 调用存储过程生成新的工单号
        /// </summary>
        /// <returns>生成的工单号</returns>
        public string GenWoNo()
        {
            var parameters = new DynamicParameters();
            parameters.Add("@wo_no", dbType: DbType.String, direction: ParameterDirection.Output, size: 100);

            using var conn = DBHelper.GetConnection();
            conn.Execute("sp_gen_wo_no", parameters, commandType: CommandType.StoredProcedure);
            
            return parameters.Get<string>("@wo_no");
        }
    }
}