namespace SmartCommunity.Core.DTOs
{
    /// <summary>
    /// 数据看板统计DTO
    /// </summary>
    public class DashboardDto
    {
        public int TotalElderly { get; set; }
        public int TotalWorkers { get; set; }
        public int TotalFamilies { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int TodayOrders { get; set; }
        public int ActiveAlarms { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TodayRevenue { get; set; }
    }

    /// <summary>
    /// 订单统计DTO
    /// </summary>
    public class OrderStatsDto
    {
        public string Date { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public decimal Revenue { get; set; }
    }

    /// <summary>
    /// 服务人员收入统计DTO
    /// </summary>
    public class WorkerIncomeDto
    {
        public int WorkerId { get; set; }
        public string WorkerName { get; set; } = string.Empty;
        public int CompletedOrders { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal AverageRating { get; set; }
    }

    /// <summary>
    /// 工作记录DTO
    /// </summary>
    public class WorkRecordDto
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public string? ElderlyName { get; set; }
        public DateTime? ServiceTime { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public decimal Amount { get; set; }
        public int? Rating { get; set; }
    }
}
