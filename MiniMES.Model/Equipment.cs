namespace MiniMES.Model
{
    public class Equipment
    {
        public int Id { get; set; }
        public string? EqCode { get; set; }
        public string? EqName { get; set; }
        public string? LineName { get; set; }
        public int Status { get; set; }
        public DateTime CreateTime { get; set; }
        public string? CreateBy { get; set; }
        public int IsDeleted { get; set; }

        public string StatusText => Status switch
        {
            1 => "正常",
            2 => "维修中",
            3 => "停用",
            _ => "未知"
        };
    }
}