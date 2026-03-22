namespace MiniMES.Model
{
    public class ReportRecord
    {
        public int Id { get; set; }
        public int WoId { get; set; }
        public string? WoNo { get; set; }
        public int ProcId { get; set; }
        public string? ProcName { get; set; }
        public int? EqId { get; set; }
        public string? EqName { get; set; }
        public int DoneQty { get; set; }
        public int DefectQty { get; set; }
        public int GoodQty { get; set; }
        public string? Operator { get; set; }
        public DateTime ReportTime { get; set; }
        public string? Remark { get; set; }
        public DateTime CreateTime { get; set; }
        public string? CreateBy { get; set; }
        public int IsDeleted { get; set; }
    }
}