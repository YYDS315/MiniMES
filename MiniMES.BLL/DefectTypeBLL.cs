using MiniMES.DAL;
using MiniMES.Model;

namespace MiniMES.BLL
{
    public class DefectTypeBLL
    {
        private readonly DefectTypeDAL _dal = new DefectTypeDAL();

        public List<DefectType> GetAll() => _dal.GetAll();
        public List<DefectType> Search(string kw) => _dal.Search(kw);

        public (bool ok, string msg) Insert(DefectType dt)
        {
            if (string.IsNullOrWhiteSpace(dt.Name))
                return (false, "不良类型名称不能为空");
            if (!string.IsNullOrWhiteSpace(dt.Code) && _dal.CodeExists(dt.Code))
                return (false, "不良类型编码已存在");
            var rows = _dal.Insert(dt);
            if (rows > 0)
            {
                LogHelper.Log("不良类型", "新增", $"不良类型：{dt.Code}-{dt.Name}");
                return (true, "新增成功");
            }
            return (false, "新增失败");
        }

        public (bool ok, string msg) Update(DefectType dt)
        {
            if (string.IsNullOrWhiteSpace(dt.Name))
                return (false, "不良类型名称不能为空");
            if (!string.IsNullOrWhiteSpace(dt.Code) && _dal.CodeExists(dt.Code, dt.Id))
                return (false, "不良类型编码已被其他记录使用");
            var rows = _dal.Update(dt);
            return rows > 0 ? (true, "修改成功") : (false, "修改失败");
        }

        public void Delete(int id) => _dal.Delete(id);
    }
}