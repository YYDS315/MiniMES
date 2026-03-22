namespace MiniMES.Model
{
    public class Process
    {
        public int Id { get; set; }
        public string? ProcCode { get; set; }
        public string? ProcName { get; set; }
        public decimal? StdTime { get; set; }
        public DateTime CreateTime { get; set; }
        public string? CreateBy { get; set; }
        public int IsDeleted { get; set; }
    }
}