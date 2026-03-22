using MiniMES.DAL;
using System.Data;

namespace MiniMES.BLL
{
    public class OperationLogBLL
    {
        private readonly OperationLogDAL _dal = new OperationLogDAL();

        public DataTable GetList(DateTime start, DateTime end, string module = "全部")
            => _dal.GetList(start, end, module);

        public DataTable GetRecent(int topN = 50) => _dal.GetRecent(topN);

        /// <summary>
        /// 获取模块列表，用于界面下拉框，固定项+"全部"排在最前
        /// </summary>
        public List<string> GetModules()
        {
            var list = _dal.GetModules();
            list.Insert(0, "全部");
            return list;
        }
    }
}