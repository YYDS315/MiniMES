namespace MiniMES.Model
{
    public class WoProcess
    {
        public int Id { get; set; }
        public int WoId { get; set; }
        public int ProcId { get; set; }
        public string? ProcName { get; set; }
        public int SeqNo { get; set; }
        public int PlanQty { get; set; }
        public int DoneQty { get; set; }
        public int DefectQty { get; set; }
        public int Status { get; set; }
        public DateTime CreateTime { get; set; }
        public string? CreateBy { get; set; }
        public int IsDeleted { get; set; }
    }
}