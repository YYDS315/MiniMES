using MiniMES.DAL;
using MiniMES.Model;

namespace MiniMES.BLL
{
    /// <summary>
    /// 工序业务逻辑类
    /// </summary>
    public class ProcessBLL
    {
        private readonly ProcessDAL _dal = new ProcessDAL();

        /// <summary>
        /// 获取所有未删除工序
        /// </summary>
        public List<Process> GetAll() => _dal.GetAll();

        /// <summary>
        /// 按关键字模糊查询工序
        /// </summary>
        public List<Process> Search(string kw) => _dal.Search(kw);

        /// <summary>
        /// 新增工序
        /// </summary>
        public (bool ok, string msg) Insert(Process p)
        {
            if (string.IsNullOrWhiteSpace(p.ProcCode))
                return (false, "工序编码不能为空");
            if (string.IsNullOrWhiteSpace(p.ProcName))
                return (false, "工序名称不能为空");
            if (p.StdTime < 0)
                return (false, "标准工时不能小于0");
            if (string.IsNullOrWhiteSpace(p.ProcCode) || _dal.CodeExists(p.ProcCode))
                return (false, "工序编码不能为空或已存在");

            p.CreateBy = "admin";
            var rows = _dal.Insert(p);
            if (rows > 0)
            {
                LogHelper.Log("工序管理", "新增", $"工序：{p.ProcCode}-{p.ProcName}");
                return (true, "新增成功");
            }
            return (false, "新增失败");
        }

        /// <summary>
        /// 修改工序
        /// </summary>
        public (bool ok, string msg) Update(Process p)
        {
            if (string.IsNullOrWhiteSpace(p.ProcName))
                return (false, "工序名称不能为空");
            if (p.StdTime < 0)
                return (false, "标准工时不能小于0");
            if (string.IsNullOrWhiteSpace(p.ProcCode) || _dal.CodeExists(p.ProcCode, p.Id))
                return (false, "工序编码不能为空或已被其他记录使用");

            var rows = _dal.Update(p);
            if (rows > 0)
            {
                LogHelper.Log("工序管理", "修改", $"工序ID：{p.Id}，{p.ProcCode}-{p.ProcName}");
                return (true, "修改成功");
            }
            return (false, "修改失败");
        }

        /// <summary>
        /// 删除工序（软删除）
        /// </summary>
        public void Delete(int id)
        {
            _dal.Delete(id);
            LogHelper.Log("工序管理", "删除", $"工序ID：{id}");
        }
    }
}