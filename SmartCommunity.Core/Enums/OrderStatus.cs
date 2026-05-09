namespace SmartCommunity.Core.Enums
{
    /// <summary>
    /// 订单/工单状态枚举
    /// </summary>
    public enum OrderStatus
    {
        Pending = 0,        // 待派单
        Assigned = 1,       // 已派单
        Accepted = 2,       // 已接单
        InProgress = 3,     // 服务中
        Completed = 4,      // 已完成
        Cancelled = 5,      // 已取消
        Rated = 6           // 已评价
    }
}
