using Microsoft.EntityFrameworkCore;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Enums;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.Service.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _uow;

        public OrderService(IUnitOfWork uow) => _uow = uow;

        public async Task<ApiResponse<OrderDto>> CreateAsync(int userId, OrderCreateDto dto)
        {
            var serviceItem = await _uow.ServiceItems.GetByIdAsync(dto.ServiceItemId);
            if (serviceItem == null) return ApiResponse<OrderDto>.Fail("服务项目不存在");

            var user = await _uow.Users.GetByIdAsync(userId);
            if (user == null) return ApiResponse<OrderDto>.Fail("用户不存在");

            // 家属代为预约时，订单归属老人
            int orderUserId = userId;
            int? bookedBy = null;
            if (dto.ElderlyId.HasValue && dto.ElderlyId.Value != userId)
            {
                var elderly = await _uow.Users.GetByIdAsync(dto.ElderlyId.Value);
                if (elderly == null) return ApiResponse<OrderDto>.Fail("老人用户不存在");
                orderUserId = dto.ElderlyId.Value;
                bookedBy = userId;
            }

            var order = new Order
            {
                OrderNo = GenerateOrderNo(),
                ServiceItemId = dto.ServiceItemId,
                UserId = orderUserId,
                Status = OrderStatus.Pending,
                PayStatus = PayStatus.Unpaid,
                Amount = serviceItem.Price,
                ServiceTime = dto.ServiceTime,
                ServiceAddress = dto.ServiceAddress,
                Remark = dto.Remark,
                BookedBy = bookedBy,
                CreatedAt = DateTime.Now
            };

            await _uow.Orders.AddAsync(order);
            await _uow.SaveChangesAsync();

            return ApiResponse<OrderDto>.Success(await MapToDtoAsync(order), "预约成功");
        }

        public async Task<ApiResponse<OrderDto>> GetByIdAsync(int id)
        {
            var order = await GetOrderWithIncludes(id);
            if (order == null) return ApiResponse<OrderDto>.Fail("订单不存在");
            return ApiResponse<OrderDto>.Success(await MapToDtoAsync(order));
        }

        public async Task<ApiResponse<PageResponse<OrderDto>>> GetPagedAsync(OrderStatus? status, PageRequest request)
        {
            var result = await _uow.Orders.GetPagedByStatusAsync(status, request);
            return ApiResponse<PageResponse<OrderDto>>.Success(new PageResponse<OrderDto>
            {
                Items = result.Items.Select(o => MapToDtoSimple(o)).ToList(),
                Total = result.Total,
                Page = result.Page,
                PageSize = result.PageSize
            });
        }

        public async Task<ApiResponse<List<OrderDto>>> GetByUserIdAsync(int userId)
        {
            var orders = await _uow.Orders.GetByUserIdAsync(userId);
            return ApiResponse<List<OrderDto>>.Success(orders.Select(MapToDtoSimple).ToList());
        }

        public async Task<ApiResponse<List<OrderDto>>> GetByWorkerIdAsync(int workerId)
        {
            var orders = await _uow.Orders.GetByWorkerIdAsync(workerId);
            return ApiResponse<List<OrderDto>>.Success(orders.Select(MapToDtoSimple).ToList());
        }

        public async Task<ApiResponse<List<OrderDto>>> GetByBookedByIdAsync(int bookedById)
        {
            var orders = await _uow.Orders.Query()
                .Include(o => o.ServiceItem)
                .Include(o => o.User)
                .Include(o => o.Worker)
                .Where(o => o.BookedBy == bookedById)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
            return ApiResponse<List<OrderDto>>.Success(orders.Select(MapToDtoSimple).ToList());
        }

        public async Task<ApiResponse<List<OrderDto>>> GetElderlyOrdersAsync(int familyUserId)
        {
            // 获取该家属绑定的所有老人ID
            var elderlyUserIds = await _uow.FamilyRelations.Query()
                .Where(f => f.FamilyUserId == familyUserId)
                .Select(f => f.ElderlyUserId)
                .ToListAsync();

            if (elderlyUserIds.Count == 0)
                return ApiResponse<List<OrderDto>>.Success(new List<OrderDto>());

            // 查询这些老人的所有订单 + 家属自己代预约的订单
            var orders = await _uow.Orders.Query()
                .Include(o => o.ServiceItem)
                .Include(o => o.User)
                .Include(o => o.Worker)
                .Where(o => elderlyUserIds.Contains(o.UserId) || o.BookedBy == familyUserId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return ApiResponse<List<OrderDto>>.Success(orders.Select(MapToDtoSimple).ToList());
        }

        public async Task<ApiResponse<List<OrderDto>>> GetAvailableAsync()
        {
            var orders = await _uow.Orders.Query()
                .Include(o => o.ServiceItem)
                .Include(o => o.User)
                .Where(o => o.Status == OrderStatus.Pending || (o.Status == OrderStatus.Assigned && o.WorkerId == null))
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
            return ApiResponse<List<OrderDto>>.Success(orders.Select(MapToDtoSimple).ToList());
        }

        public async Task<ApiResponse<OrderDto>> AssignAsync(int orderId, OrderAssignDto dto)
        {
            var order = await GetOrderWithIncludes(orderId);
            if (order == null) return ApiResponse<OrderDto>.Fail("订单不存在");
            if (order.Status != OrderStatus.Pending) return ApiResponse<OrderDto>.Fail("该订单不可派单");

            order.WorkerId = dto.WorkerId;
            order.Status = OrderStatus.Assigned;
            order.UpdatedAt = DateTime.Now;

            _uow.Orders.Update(order);
            await _uow.SaveChangesAsync();

            return ApiResponse<OrderDto>.Success(await MapToDtoAsync(order), "派单成功");
        }

        public async Task<ApiResponse<OrderDto>> AcceptAsync(int orderId, int workerId)
        {
            var order = await GetOrderWithIncludes(orderId);
            if (order == null) return ApiResponse<OrderDto>.Fail("订单不存在");

            // 支持抢单（Pending）和接单（Assigned）
            if (order.Status == OrderStatus.Pending)
            {
                order.WorkerId = workerId;
            }
            else if (order.Status == OrderStatus.Assigned)
            {
                if (order.WorkerId != workerId) return ApiResponse<OrderDto>.Fail("非指派服务人员");
            }
            else
            {
                return ApiResponse<OrderDto>.Fail("该订单不可接单");
            }

            order.Status = OrderStatus.Accepted;
            order.UpdatedAt = DateTime.Now;

            _uow.Orders.Update(order);
            await _uow.SaveChangesAsync();

            return ApiResponse<OrderDto>.Success(await MapToDtoAsync(order), "接单成功");
        }

        public async Task<ApiResponse<OrderDto>> CheckInAsync(int orderId, int workerId)
        {
            var order = await GetOrderWithIncludes(orderId);
            if (order == null) return ApiResponse<OrderDto>.Fail("订单不存在");
            if (order.Status != OrderStatus.Accepted) return ApiResponse<OrderDto>.Fail("该订单不可签到");
            if (order.WorkerId != workerId) return ApiResponse<OrderDto>.Fail("非指派服务人员");

            order.Status = OrderStatus.InProgress;
            order.CheckInTime = DateTime.Now;
            order.UpdatedAt = DateTime.Now;

            _uow.Orders.Update(order);
            await _uow.SaveChangesAsync();

            return ApiResponse<OrderDto>.Success(await MapToDtoAsync(order), "签到成功");
        }

        public async Task<ApiResponse<OrderDto>> CheckOutAsync(int orderId, int workerId)
        {
            var order = await GetOrderWithIncludes(orderId);
            if (order == null) return ApiResponse<OrderDto>.Fail("订单不存在");
            if (order.Status != OrderStatus.InProgress) return ApiResponse<OrderDto>.Fail("该订单状态异常");
            if (order.WorkerId != workerId) return ApiResponse<OrderDto>.Fail("非指派服务人员");

            order.CheckOutTime = DateTime.Now;
            order.UpdatedAt = DateTime.Now;

            _uow.Orders.Update(order);
            await _uow.SaveChangesAsync();

            return ApiResponse<OrderDto>.Success(await MapToDtoAsync(order), "签出成功");
        }

        public async Task<ApiResponse<OrderDto>> CompleteAsync(int orderId, int workerId, OrderCompleteDto dto)
        {
            var order = await GetOrderWithIncludes(orderId);
            if (order == null) return ApiResponse<OrderDto>.Fail("订单不存在");
            if (order.Status != OrderStatus.InProgress) return ApiResponse<OrderDto>.Fail("该订单未在服务中");
            if (order.WorkerId != workerId) return ApiResponse<OrderDto>.Fail("非指派服务人员");

            order.Status = OrderStatus.Completed;
            order.ServiceRecord = dto.ServiceRecord;
            order.UpdatedAt = DateTime.Now;

            _uow.Orders.Update(order);
            await _uow.SaveChangesAsync();

            return ApiResponse<OrderDto>.Success(await MapToDtoAsync(order), "服务完成");
        }

        public async Task<ApiResponse<OrderDto>> CancelAsync(int orderId, int userId)
        {
            var order = await GetOrderWithIncludes(orderId);
            if (order == null) return ApiResponse<OrderDto>.Fail("订单不存在");
            if (order.UserId != userId && order.BookedBy != userId)
                return ApiResponse<OrderDto>.Fail("无权操作此订单");
            if (order.Status is OrderStatus.Completed or OrderStatus.Rated)
                return ApiResponse<OrderDto>.Fail("已完成的订单不可取消");
            if (order.Status is OrderStatus.InProgress)
                return ApiResponse<OrderDto>.Fail("服务进行中不可取消");

            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.Now;

            _uow.Orders.Update(order);
            await _uow.SaveChangesAsync();

            return ApiResponse<OrderDto>.Success(await MapToDtoAsync(order), "已取消");
        }

        public async Task<ApiResponse<OrderDto>> RateAsync(int orderId, int userId, OrderRateDto dto)
        {
            var order = await GetOrderWithIncludes(orderId);
            if (order == null) return ApiResponse<OrderDto>.Fail("订单不存在");
            if (order.UserId != userId) return ApiResponse<OrderDto>.Fail("无权操作此订单");
            if (order.Status != OrderStatus.Completed) return ApiResponse<OrderDto>.Fail("该订单未完成");

            order.Status = OrderStatus.Rated;
            order.Rating = dto.Rating;
            order.RatingContent = dto.Content;
            order.UpdatedAt = DateTime.Now;

            _uow.Orders.Update(order);
            await _uow.SaveChangesAsync();

            return ApiResponse<OrderDto>.Success(await MapToDtoAsync(order), "评价成功");
        }

        public async Task<ApiResponse<object>> PayAsync(int orderId, int userId)
        {
            var order = await _uow.Orders.GetByIdAsync(orderId);
            if (order == null) return ApiResponse<object>.Fail("订单不存在");
            if (order.UserId != userId && order.BookedBy != userId)
                return ApiResponse<object>.Fail("无权操作此订单");
            if (order.Status == OrderStatus.Cancelled) return ApiResponse<object>.Fail("已取消的订单不可支付");
            if (order.PayStatus == PayStatus.Paid) return ApiResponse<object>.Fail("已支付");

            order.PayStatus = PayStatus.Paid;
            order.UpdatedAt = DateTime.Now;

            _uow.Orders.Update(order);
            await _uow.SaveChangesAsync();

            return ApiResponse<object>.Ok("支付成功");
        }

        private async Task<Order?> GetOrderWithIncludes(int id)
        {
            return await _uow.Orders.Query()
                .Include(o => o.ServiceItem)
                .Include(o => o.User)
                .Include(o => o.Worker)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        private static string GenerateOrderNo()
            => DateTime.Now.ToString("yyyyMMddHHmmssffff") + Guid.NewGuid().ToString("N")[..4];

        private async Task<OrderDto> MapToDtoAsync(Order o) => new()
        {
            Id = o.Id,
            OrderNo = o.OrderNo,
            ServiceItemId = o.ServiceItemId,
            ServiceItemName = o.ServiceItem?.Name,
            UserId = o.UserId,
            UserName = o.User?.RealName,
            UserPhone = o.User?.Phone,
            WorkerId = o.WorkerId,
            WorkerName = o.Worker?.RealName,
            Status = o.Status,
            PayStatus = o.PayStatus,
            Amount = o.Amount,
            ServiceTime = o.ServiceTime,
            ServiceAddress = o.ServiceAddress,
            Remark = o.Remark,
            BookedBy = o.BookedBy,
            CheckInTime = o.CheckInTime,
            CheckOutTime = o.CheckOutTime,
            ServiceRecord = o.ServiceRecord,
            Rating = o.Rating,
            RatingContent = o.RatingContent,
            CreatedAt = o.CreatedAt
        };

        private static OrderDto MapToDtoSimple(Order o) => new()
        {
            Id = o.Id,
            OrderNo = o.OrderNo,
            ServiceItemId = o.ServiceItemId,
            ServiceItemName = o.ServiceItem?.Name,
            UserId = o.UserId,
            UserName = o.User?.RealName,
            UserPhone = o.User?.Phone,
            WorkerId = o.WorkerId,
            WorkerName = o.Worker?.RealName,
            Status = o.Status,
            PayStatus = o.PayStatus,
            Amount = o.Amount,
            ServiceTime = o.ServiceTime,
            ServiceAddress = o.ServiceAddress,
            Remark = o.Remark,
            BookedBy = o.BookedBy,
            CheckInTime = o.CheckInTime,
            CheckOutTime = o.CheckOutTime,
            ServiceRecord = o.ServiceRecord,
            Rating = o.Rating,
            RatingContent = o.RatingContent,
            CreatedAt = o.CreatedAt
        };
    }
}
