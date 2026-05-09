using System.Linq.Expressions;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Enums;

namespace SmartCommunity.Core.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<PageResponse<T>> GetPagedAsync(PageRequest request);
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        Task<T> AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        void Update(T entity);
        void Remove(T entity);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        IQueryable<T> Query();
    }

    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<List<User>> GetByRoleAsync(UserRole role);
    }

    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order?> GetByOrderNoAsync(string orderNo);
        Task<List<Order>> GetByUserIdAsync(int userId);
        Task<List<Order>> GetByWorkerIdAsync(int workerId);
        Task<PageResponse<Order>> GetPagedByStatusAsync(OrderStatus? status, PageRequest request);
    }

    public interface IHealthDataRepository : IGenericRepository<HealthData>
    {
        Task<List<HealthData>> GetByElderlyIdAsync(int elderlyId, DateTime? start = null, DateTime? end = null);
        Task<List<HealthStatsDto>> GetHealthStatsAsync(int elderlyId, int days = 7);
    }

    public interface IAlarmRepository : IGenericRepository<Alarm>
    {
        Task<List<Alarm>> GetUnHandledAsync();
        Task<List<Alarm>> GetByUserIdAsync(int userId);
    }
}
