using SmartCommunity.Core.Enums;

namespace SmartCommunity.Core.DTOs
{
    public class ServiceItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public decimal Price { get; set; }
        public string? Icon { get; set; }
        public string? ImageUrl { get; set; }
        public int Duration { get; set; }
        public bool IsActive { get; set; }
    }

    public class ServiceItemCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public decimal Price { get; set; }
        public string? Icon { get; set; }
        public string? ImageUrl { get; set; }
        public int Duration { get; set; }
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = string.Empty;
        public int ServiceItemId { get; set; }
        public string? ServiceItemName { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserPhone { get; set; }
        public int? WorkerId { get; set; }
        public string? WorkerName { get; set; }
        public OrderStatus Status { get; set; }
        public PayStatus PayStatus { get; set; }
        public decimal Amount { get; set; }
        public DateTime? ServiceTime { get; set; }
        public string? ServiceAddress { get; set; }
        public string? Remark { get; set; }
        public int? BookedBy { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string? ServiceRecord { get; set; }
        public int? Rating { get; set; }
        public string? RatingContent { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class OrderCreateDto
    {
        public int ServiceItemId { get; set; }
        public DateTime? ServiceTime { get; set; }
        public string? ServiceAddress { get; set; }
        public string? Remark { get; set; }
        public int? ElderlyId { get; set; }
    }

    public class OrderAssignDto
    {
        public int WorkerId { get; set; }
    }

    public class OrderRateDto
    {
        public int Rating { get; set; }
        public string? Content { get; set; }
    }

    public class OrderCompleteDto
    {
        public string? ServiceRecord { get; set; }
    }
}
