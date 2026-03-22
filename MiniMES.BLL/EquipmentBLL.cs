using MiniMES.DAL;
using MiniMES.Model;

namespace MiniMES.BLL
{
    /// <summary>
    /// 设备业务逻辑类
    /// </summary>
    public class EquipmentBLL
    {
        private readonly EquipmentDAL _dal = new EquipmentDAL();

        /// <summary>
        /// 获取所有未删除设备
        /// </summary>
        public List<Equipment> GetAll() => _dal.GetAll();

        /// <summary>
        /// 获取所有正常可用的设备
        /// </summary>
        public List<Equipment> GetActive() => _dal.GetActive();

        /// <summary>
        /// 按关键字搜索设备（编码/名称模糊查）
        /// </summary>
        public List<Equipment> Search(string kw) => _dal.Search(kw);

        /// <summary>
        /// 新增设备
        /// </summary>
        public (bool ok, string msg) Insert(Equipment e)
        {
            if (string.IsNullOrWhiteSpace(e.EqCode))
                return (false, "设备编码不能为空");
            if (string.IsNullOrWhiteSpace(e.EqName))
                return (false, "设备名称不能为空");

            e.CreateBy = "admin";
            var rows = _dal.Insert(e);
            if (rows > 0)
            {
                LogHelper.Log("设备管理", "新增", $"设备：{e.EqCode}-{e.EqName}");
                return (true, "新增成功");
            }
            return (false, "新增失败");
        }

        /// <summary>
        /// 修改设备
        /// </summary>
        public (bool ok, string msg) Update(Equipment e)
        {
            if (string.IsNullOrWhiteSpace(e.EqName))
                return (false, "设备名称不能为空");

            var rows = _dal.Update(e);
            if (rows > 0)
            {
                LogHelper.Log("设备管理", "修改", $"设备ID：{e.Id}，{e.EqCode}-{e.EqName}");
                return (true, "修改成功");
            }
            return (false, "修改失败");
        }

        /// <summary>
        /// 删除设备（软删除）
        /// </summary>
        public void Delete(int id)
        {
            _dal.Delete(id);
            LogHelper.Log("设备管理", "删除", $"设备ID：{id}");
        }
    }
}