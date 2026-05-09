using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Enums;
using SmartCommunity.Core.Interfaces;
using SmartCommunity.Infrastructure.Data;

namespace SmartCommunity.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public virtual async Task<List<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public virtual async Task<PageResponse<T>> GetPagedAsync(PageRequest request)
        {
            var query = _dbSet.AsQueryable();

            var total = await query.CountAsync();
            var items = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new PageResponse<T>
            {
                Items = items,
                Total = total,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }

        public virtual async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
            => await _dbSet.Where(predicate).ToListAsync();

        public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
            => await _dbSet.FirstOrDefaultAsync(predicate);

        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public virtual async Task AddRangeAsync(IEnumerable<T> entities)
            => await _dbSet.AddRangeAsync(entities);

        public virtual void Update(T entity) => _dbSet.Update(entity);

        public virtual void Remove(T entity) => _dbSet.Remove(entity);

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
            => predicate == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(predicate);

        public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
            => await _dbSet.AnyAsync(predicate);

        public virtual IQueryable<T> Query() => _dbSet.AsQueryable();
    }

    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public async Task<User?> GetByUsernameAsync(string username)
            => await _dbSet.FirstOrDefaultAsync(u => u.Username == username);

        public async Task<List<User>> GetByRoleAsync(UserRole role)
            => await _dbSet.Where(u => u.Role == role).ToListAsync();
    }

    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context) { }

        public async Task<Order?> GetByOrderNoAsync(string orderNo)
            => await _dbSet.Include(o => o.ServiceItem).Include(o => o.User).Include(o => o.Worker)
                .FirstOrDefaultAsync(o => o.OrderNo == orderNo);

        public async Task<List<Order>> GetByUserIdAsync(int userId)
            => await _dbSet.Include(o => o.ServiceItem).Include(o => o.User).Include(o => o.Worker)
                .Where(o => o.UserId == userId).OrderByDescending(o => o.CreatedAt).ToListAsync();

        public async Task<List<Order>> GetByWorkerIdAsync(int workerId)
            => await _dbSet.Include(o => o.ServiceItem).Include(o => o.User).Include(o => o.Worker)
                .Where(o => o.WorkerId == workerId).OrderByDescending(o => o.CreatedAt).ToListAsync();

        public async Task<PageResponse<Order>> GetPagedByStatusAsync(OrderStatus? status, PageRequest request)
        {
            var query = _dbSet
                .Include(o => o.ServiceItem)
                .Include(o => o.User)
                .Include(o => o.Worker)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(o => o.Status == status.Value);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new PageResponse<Order> { Items = items, Total = total, Page = request.Page, PageSize = request.PageSize };
        }
    }

    public class HealthDataRepository : GenericRepository<HealthData>, IHealthDataRepository
    {
        public HealthDataRepository(AppDbContext context) : base(context) { }

        public async Task<List<HealthData>> GetByElderlyIdAsync(int elderlyId, DateTime? start = null, DateTime? end = null)
        {
            var query = _dbSet.Where(h => h.ElderlyId == elderlyId);
            if (start.HasValue) query = query.Where(h => h.RecordTime >= start.Value);
            if (end.HasValue) query = query.Where(h => h.RecordTime <= end.Value);
            return await query.OrderByDescending(h => h.RecordTime).ToListAsync();
        }

        public async Task<List<HealthStatsDto>> GetHealthStatsAsync(int elderlyId, int days = 7)
        {
            var start = DateTime.Now.AddDays(-days);
            return await _dbSet
                .Where(h => h.ElderlyId == elderlyId && h.RecordTime >= start)
                .GroupBy(h => h.RecordTime.Date)
                .Select(g => new HealthStatsDto
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    AvgHeartRate = g.Average(h => h.HeartRate),
                    AvgBloodPressureHigh = g.Average(h => h.BloodPressureHigh),
                    AvgBloodPressureLow = g.Average(h => h.BloodPressureLow),
                    AvgBloodSugar = g.Average(h => h.BloodSugar)
                })
                .OrderBy(s => s.Date)
                .ToListAsync();
        }
    }

    public class AlarmRepository : GenericRepository<Alarm>, IAlarmRepository
    {
        public AlarmRepository(AppDbContext context) : base(context) { }

        public async Task<List<Alarm>> GetUnHandledAsync()
            => await _dbSet.Include(a => a.User).Where(a => !a.IsHandled)
                .OrderByDescending(a => a.CreatedAt).ToListAsync();

        public async Task<List<Alarm>> GetByUserIdAsync(int userId)
            => await _dbSet.Include(a => a.User).Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt).ToListAsync();
    }
}
