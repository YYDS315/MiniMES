namespace MiniMES.Model
{
    public class WorkOrder
    {
        public int Id { get; set; }
        public string? WoNo { get; set; }
        public int MatId { get; set; }
        public string? MatName { get; set; }
        public int PlanQty { get; set; }
        public int CompleteQty { get; set; }
        public int Status { get; set; }
        public DateTime? PlanStart { get; set; }
        public DateTime? PlanEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }
        public string? Remark { get; set; }
        public DateTime CreateTime { get; set; }
        public string? CreateBy { get; set; }
        public int IsDeleted { get; set; }

        public string StatusText => Status switch
        {
            0 => "待下达",
            1 => "已下达",
            2 => "生产中",
            3 => "已完成",
            4 => "关闭",
            _ => "未知"
        };

        public string CompleteRate
        {
            get
            {
                if (PlanQty <= 0) return "0.0%";
                var rate = (decimal)CompleteQty / PlanQty * 100;
                return $"{rate:F1}%";
            }
        }
    }
}