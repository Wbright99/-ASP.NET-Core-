namespace SmartCommunity.Core.Entities
{
    /// <summary>
    /// 服务人员排班表
    /// </summary>
    public class WorkerSchedule
    {
        public int Id { get; set; }
        public int WorkerId { get; set; }
        public DateTime WorkDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User Worker { get; set; } = null!;
    }
}
