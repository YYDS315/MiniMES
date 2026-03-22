namespace MiniMES.Model
{
    public class DefectType
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public DateTime CreateTime { get; set; }
        public int IsDeleted { get; set; }
    }
}