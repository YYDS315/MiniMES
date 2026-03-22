namespace MiniMES.Model
{
    public class Material
    {
        public int Id { get; set; }
        public string? MatCode { get; set; }
        public string? MatName { get; set; }
        public string? Spec { get; set; }
        public string? Unit { get; set; }
        public DateTime CreateTime { get; set; }
        public string? CreateBy { get; set; }
        public int IsDeleted { get; set; }
    }
}