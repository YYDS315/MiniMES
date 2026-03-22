using MiniMES.DAL;
using MiniMES.Model;
using System.Data;

namespace MiniMES.BLL
{
    /// <summary>
    /// 报工业务逻辑类
    /// </summary>
    public class ReportRecordBLL
    {
        private readonly ReportRecordDAL _dal = new ReportRecordDAL();

        /// <summary>
        /// 查询指定工单的所有报工记录
        /// </summary>
        public List<ReportRecord> GetByWo(int woId) => _dal.GetByWo(woId);

        /// <summary>
        /// 按日期范围查询生产日报
        /// </summary>
        public DataTable GetDailyReport(DateTime start, DateTime end) => _dal.GetDailyReport(start, end);

        /// <summary>
        /// 提交过站报工
        /// </summary>
        public (bool ok, string msg) Submit(ReportRecord rec)
        {
            if (rec.WoId <= 0)
                return (false, "请选择工单");
            if (rec.ProcId <= 0)
                return (false, "请选择工序");
            if (rec.DoneQty <= 0)
                return (false, "完工数量必须大于0");
            if (rec.DefectQty < 0 || rec.DefectQty > rec.DoneQty)
                return (false, "不良数量不能大于完工数量");
            if (string.IsNullOrWhiteSpace(rec.Operator))
                return (false, "操作人员不能为空");

            rec.CreateBy = "admin";
            rec.GoodQty = rec.DoneQty - rec.DefectQty; // 自动计算良品数

            var success = _dal.Insert(rec);
            if (success)
            {
                LogHelper.Log("报工管理", "过站报工", $"工单ID：{rec.WoId}，工序ID：{rec.ProcId}，完工数：{rec.DoneQty}");
                return (true, "报工成功");
            }
            return (false, "报工失败");
        }
    }
}