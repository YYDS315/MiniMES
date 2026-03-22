namespace MiniMES.Model
{
    public class DefectRecord
    {
        public int Id { get; set; }
        public int WoId { get; set; }
        public string? WoNo { get; set; }
        public int ProcId { get; set; }
        public int DefectTypeId { get; set; }
        public string? DefectTypeName { get; set; }
        public int DefectQty { get; set; }
        public string? Handler { get; set; }
        public string? HandleResult { get; set; }
        public DateTime RecordTime { get; set; }
        public DateTime CreateTime { get; set; }
        public string? CreateBy { get; set; }
        public int IsDeleted { get; set; }
    }
}