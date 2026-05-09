namespace SmartCommunity.Core.Entities
{
    /// <summary>
    /// 操作日志表
    /// </summary>
    public class OperationLog
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string? Username { get; set; }
        public string? Module { get; set; }
        public string? Action { get; set; }
        public string? Method { get; set; }
        public string? Url { get; set; }
        public string? Params { get; set; }
        public string? Result { get; set; }
        public long ElapsedMs { get; set; }
        public string? Ip { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
