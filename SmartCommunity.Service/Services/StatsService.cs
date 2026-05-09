using Microsoft.EntityFrameworkCore;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Enums;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.Service.Services
{
    public class StatsService : IStatsService
    {
        private readonly IUnitOfWork _uow;

        public StatsService(IUnitOfWork uow) => _uow = uow;

        public async Task<ApiResponse<DashboardDto>> GetDashboardAsync()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var totalElderly = await _uow.Users.CountAsync(u => u.Role == UserRole.Elderly);
            var totalWorkers = await _uow.Users.CountAsync(u => u.Role == UserRole.Worker);
            var totalFamilies = await _uow.Users.CountAsync(u => u.Role == UserRole.Family);
            var totalOrders = await _uow.Orders.CountAsync();
            var pendingOrders = await _uow.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
            var completedOrders = await _uow.Orders.CountAsync(o => o.Status == OrderStatus.Completed || o.Status == OrderStatus.Rated);
            var todayOrders = await _uow.Orders.CountAsync(o => o.CreatedAt >= today && o.CreatedAt < tomorrow);
            var activeAlarms = await _uow.Alarms.CountAsync(a => !a.IsHandled);

            // 使用数据库端聚合，不加载全部数据到内存
            var totalRevenue = await _uow.Orders.Query()
                .Where(o => o.PayStatus == PayStatus.Paid)
                .SumAsync(o => o.Amount);
            var todayRevenue = await _uow.Orders.Query()
                .Where(o => o.PayStatus == PayStatus.Paid && o.CreatedAt >= today && o.CreatedAt < tomorrow)
                .SumAsync(o => o.Amount);

            return ApiResponse<DashboardDto>.Success(new DashboardDto
            {
                TotalElderly = totalElderly,
                TotalWorkers = totalWorkers,
                TotalFamilies = totalFamilies,
                TotalOrders = totalOrders,
                PendingOrders = pendingOrders,
                CompletedOrders = completedOrders,
                TodayOrders = todayOrders,
                ActiveAlarms = activeAlarms,
                TotalRevenue = totalRevenue,
                TodayRevenue = todayRevenue
            });
        }

        public async Task<ApiResponse<List<OrderStatsDto>>> GetOrderStatsAsync(int days)
        {
            var start = DateTime.Today.AddDays(-days);

            // 使用数据库端 GroupBy
            var stats = await _uow.Orders.Query()
                .Where(o => o.CreatedAt >= start)
                .GroupBy(o => o.CreatedAt.Date)
                .Select(g => new OrderStatsDto
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    TotalOrders = g.Count(),
                    CompletedOrders = g.Count(o => o.Status == OrderStatus.Completed || o.Status == OrderStatus.Rated),
                    Revenue = g.Where(o => o.PayStatus == PayStatus.Paid).Sum(o => o.Amount)
                })
                .OrderBy(s => s.Date)
                .ToListAsync();

            return ApiResponse<List<OrderStatsDto>>.Success(stats);
        }

        public async Task<ApiResponse<List<WorkerIncomeDto>>> GetWorkerIncomeAsync()
        {
            var workers = await _uow.Users.FindAsync(u => u.Role == UserRole.Worker);

            // 一次性查询所有已完成订单，避免N+1问题
            var completedOrders = await _uow.Orders.Query()
                .Where(o => (o.Status == OrderStatus.Completed || o.Status == OrderStatus.Rated) && o.WorkerId != null)
                .ToListAsync();

            var result = workers.Select(worker =>
            {
                var workerOrders = completedOrders.Where(o => o.WorkerId == worker.Id).ToList();
                return new WorkerIncomeDto
                {
                    WorkerId = worker.Id,
                    WorkerName = worker.RealName,
                    CompletedOrders = workerOrders.Count,
                    TotalIncome = workerOrders.Where(o => o.PayStatus == PayStatus.Paid).Sum(o => o.Amount),
                    AverageRating = workerOrders.Where(o => o.Rating.HasValue)
                        .Select(o => (decimal)o.Rating!.Value)
                        .DefaultIfEmpty(0).Average()
                };
            }).ToList();

            return ApiResponse<List<WorkerIncomeDto>>.Success(result);
        }

        public async Task<ApiResponse<List<WorkRecordDto>>> GetWorkerRecordsAsync(int workerId)
        {
            var orders = await _uow.Orders.Query()
                .Include(o => o.ServiceItem)
                .Include(o => o.User)
                .Where(o => o.WorkerId == workerId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var records = orders.Select(o => new WorkRecordDto
            {
                Id = o.Id,
                OrderNo = o.OrderNo,
                ServiceName = o.ServiceItem?.Name ?? "",
                ElderlyName = o.User?.RealName,
                ServiceTime = o.ServiceTime,
                CheckInTime = o.CheckInTime,
                CheckOutTime = o.CheckOutTime,
                Amount = o.Amount,
                Rating = o.Rating
            }).ToList();

            return ApiResponse<List<WorkRecordDto>>.Success(records);
        }
    }
}
