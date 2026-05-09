using Microsoft.EntityFrameworkCore;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.Service.Services
{
    public class ServiceItemService : IServiceItemService
    {
        private readonly IUnitOfWork _uow;

        public ServiceItemService(IUnitOfWork uow) => _uow = uow;

        public async Task<ApiResponse<PageResponse<ServiceItemDto>>> GetPagedAsync(string? category, PageRequest request)
        {
            var query = _uow.ServiceItems.Query().Where(s => s.IsActive);

            if (!string.IsNullOrEmpty(category))
                query = query.Where(s => s.Category == category);

            var total = await query.CountAsync();
            var items = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(s => MapToDto(s))
                .ToListAsync();

            return ApiResponse<PageResponse<ServiceItemDto>>.Success(new PageResponse<ServiceItemDto>
            {
                Items = items,
                Total = total,
                Page = request.Page,
                PageSize = request.PageSize
            });
        }

        public async Task<ApiResponse<ServiceItemDto>> GetByIdAsync(int id)
        {
            var item = await _uow.ServiceItems.GetByIdAsync(id);
            if (item == null) return ApiResponse<ServiceItemDto>.Fail("服务项目不存在");
            return ApiResponse<ServiceItemDto>.Success(MapToDto(item));
        }

        public async Task<ApiResponse<ServiceItemDto>> CreateAsync(ServiceItemCreateDto dto)
        {
            var item = new ServiceItem
            {
                Name = dto.Name,
                Description = dto.Description,
                Category = dto.Category,
                Price = dto.Price,
                Icon = dto.Icon,
                ImageUrl = dto.ImageUrl,
                Duration = dto.Duration,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            await _uow.ServiceItems.AddAsync(item);
            await _uow.SaveChangesAsync();

            return ApiResponse<ServiceItemDto>.Success(MapToDto(item), "创建成功");
        }

        public async Task<ApiResponse<ServiceItemDto>> UpdateAsync(int id, ServiceItemCreateDto dto)
        {
            var item = await _uow.ServiceItems.GetByIdAsync(id);
            if (item == null) return ApiResponse<ServiceItemDto>.Fail("服务项目不存在");

            item.Name = dto.Name;
            item.Description = dto.Description;
            item.Category = dto.Category;
            item.Price = dto.Price;
            item.Icon = dto.Icon;
            item.ImageUrl = dto.ImageUrl;
            item.Duration = dto.Duration;

            _uow.ServiceItems.Update(item);
            await _uow.SaveChangesAsync();

            return ApiResponse<ServiceItemDto>.Success(MapToDto(item), "更新成功");
        }

        public async Task<ApiResponse<object>> ToggleActiveAsync(int id)
        {
            var item = await _uow.ServiceItems.GetByIdAsync(id);
            if (item == null) return ApiResponse<object>.Fail("服务项目不存在");

            item.IsActive = !item.IsActive;
            _uow.ServiceItems.Update(item);
            await _uow.SaveChangesAsync();

            return ApiResponse<object>.Ok(item.IsActive ? "已上架" : "已下架");
        }

        private static ServiceItemDto MapToDto(ServiceItem s) => new()
        {
            Id = s.Id,
            Name = s.Name,
            Description = s.Description,
            Category = s.Category,
            Price = s.Price,
            Icon = s.Icon,
            ImageUrl = s.ImageUrl,
            Duration = s.Duration,
            IsActive = s.IsActive
        };
    }
}
