using MiniMES.DAL;
using MiniMES.Model;

namespace MiniMES.BLL
{
    /// <summary>
    /// 生产工单业务逻辑类
    /// </summary>
    public class WorkOrderBLL
    {
        private readonly WorkOrderDAL _dal = new WorkOrderDAL();

        /// <summary>
        /// 获取所有工单，支持关键字和状态筛选
        /// </summary>
        public List<WorkOrder> GetAll(string kw = "", int status = -1) => _dal.GetAll(kw, status);

        /// <summary>
        /// 生成新的工单号
        /// </summary>
        public string GenWoNo() => _dal.GenWoNo();

        /// <summary>
        /// 创建工单
        /// </summary>
        public (bool ok, string msg) Create(WorkOrder wo)
        {
            if (wo.MatId <= 0)
                return (false, "请选择物料");
            if (wo.PlanQty <= 0)
                return (false, "计划数量必须大于0");
            if (wo.PlanStart.HasValue && wo.PlanEnd.HasValue && wo.PlanEnd < wo.PlanStart)
                return (false, "计划结束日期不能早于开始日期");

            // 自动生成工单号
            wo.WoNo = GenWoNo();
            wo.CreateBy = "admin";
            
            var rows = _dal.Insert(wo);
            if (rows > 0)
            {
                LogHelper.Log("工单管理", "创建工单", $"工单号：{wo.WoNo}，物料ID：{wo.MatId}");
                return (true, "创建成功");
            }
            return (false, "创建失败");
        }

        /// <summary>
        /// 下达工单（状态：待下达→已下达）
        /// </summary>
        public (bool ok, string msg) Issue(int woId, int currentStatus)
        {
            if (currentStatus != 0)
                return (false, "工单状态不是待下达，无法下达");

            var rows = _dal.UpdateStatus(woId, 1);
            if (rows > 0)
            {
                LogHelper.Log("工单管理", "下达工单", $"工单ID：{woId}");
                return (true, "下达成功");
            }
            return (false, "下达失败");
        }

        /// <summary>
        /// 开始生产（状态：已下达→生产中）
        /// </summary>
        public (bool ok, string msg) StartProd(int woId, int currentStatus)
        {
            if (currentStatus != 1)
                return (false, "工单状态不是已下达，无法开始生产");

            var rows = _dal.UpdateStatus(woId, 2);
            if (rows > 0)
            {
                LogHelper.Log("工单管理", "开始生产", $"工单ID：{woId}");
                return (true, "已开始生产");
            }
            return (false, "操作失败");
        }

        /// <summary>
        /// 完成工单（状态：生产中→已完成）
        /// </summary>
        public (bool ok, string msg) Finish(int woId, int currentStatus)
        {
            if (currentStatus != 2)
                return (false, "工单状态不是生产中，无法完成");

            var rows = _dal.UpdateStatus(woId, 3);
            if (rows > 0)
            {
                LogHelper.Log("工单管理", "完成工单", $"工单ID：{woId}");
                return (true, "工单已完成");
            }
            return (false, "操作失败");
        }

        /// <summary>
        /// 关闭工单（状态：已完成→关闭）
        /// </summary>
        public (bool ok, string msg) Close(int woId, int currentStatus)
        {
            if (currentStatus != 3)
                return (false, "工单状态不是已完成，无法关闭");

            var rows = _dal.UpdateStatus(woId, 4);
            if (rows > 0)
            {
                LogHelper.Log("工单管理", "关闭工单", $"工单ID：{woId}");
                return (true, "工单已关闭");
            }
            return (false, "操作失败");
        }

        /// <summary>
        /// 删除工单（软删除）
        /// </summary>
        public void Delete(int id)
        {
            _dal.Delete(id);
            LogHelper.Log("工单管理", "删除工单", $"工单ID：{id}");
        }
    }
}