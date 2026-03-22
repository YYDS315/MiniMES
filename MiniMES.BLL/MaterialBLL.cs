using MiniMES.DAL;
using MiniMES.Model;

namespace MiniMES.BLL
{
    /// <summary>
    /// 物料业务逻辑类
    /// </summary>
    public class MaterialBLL
    {
        private readonly MaterialDAL _dal = new MaterialDAL();

        /// <summary>
        /// 获取所有未删除物料
        /// </summary>
        public List<Material> GetAll() => _dal.GetAll();

        /// <summary>
        /// 按关键字模糊查询物料
        /// </summary>
        public List<Material> Search(string kw) => _dal.Search(kw);

        /// <summary>
        /// 新增物料
        /// </summary>
        public (bool ok, string msg) Insert(Material m)
        {
            if (string.IsNullOrWhiteSpace(m.MatCode))
                return (false, "物料编码不能为空");
            if (string.IsNullOrWhiteSpace(m.MatName))
                return (false, "物料名称不能为空");
            if (string.IsNullOrWhiteSpace(m.MatCode) || _dal.CodeExists(m.MatCode))
                return (false, "物料编码不能为空或已存在");

            m.CreateBy = "admin";
            var rows = _dal.Insert(m);
            if (rows > 0)
            {
                LogHelper.Log("物料管理", "新增", $"物料：{m.MatCode}-{m.MatName}");
                return (true, "新增成功");
            }
            return (false, "新增失败");
        }

        /// <summary>
        /// 修改物料
        /// </summary>
        public (bool ok, string msg) Update(Material m)
        {
            if (string.IsNullOrWhiteSpace(m.MatName))
                return (false, "物料名称不能为空");
            if (string.IsNullOrWhiteSpace(m.MatCode) || _dal.CodeExists(m.MatCode, m.Id))
                return (false, "物料编码不能为空或已被其他记录使用");

            var rows = _dal.Update(m);
            if (rows > 0)
            {
                LogHelper.Log("物料管理", "修改", $"物料ID：{m.Id}，{m.MatCode}-{m.MatName}");
                return (true, "修改成功");
            }
            return (false, "修改失败");
        }

        /// <summary>
        /// 删除物料（软删除）
        /// </summary>
        public void Delete(int id)
        {
            _dal.Delete(id);
            LogHelper.Log("物料管理", "删除", $"物料ID：{id}");
        }
    }
}