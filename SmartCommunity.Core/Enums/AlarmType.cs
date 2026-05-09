namespace SmartCommunity.Core.Enums
{
    /// <summary>
    /// 告警类型枚举
    /// </summary>
    public enum AlarmType
    {
        SOS = 1,                // SOS紧急呼叫
        HealthAbnormal = 2,     // 健康异常
        GeoFence = 3,           // 越界报警
        DeviceFault = 4         // 设备故障
    }
}
