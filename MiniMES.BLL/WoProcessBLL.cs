using MiniMES.DAL;
using MiniMES.Model;

namespace MiniMES.BLL
{
    public class WoProcessBLL
    {
        private readonly WoProcessDAL _dal = new WoProcessDAL();

        public List<WoProcess> GetByWoId(int woId) => _dal.GetByWoId(woId);

        public (bool ok, string msg) InsertBatch(List<WoProcess> list)
        {
            if (list == null || list.Count == 0)
                return (false, "工序列表不能为空");
            var rows = _dal.InsertBatch(list);
            return rows > 0 ? (true, "工序路线绑定成功") : (false, "绑定失败");
        }

        public void DeleteByWoId(int woId) => _dal.DeleteByWoId(woId);
    }
}