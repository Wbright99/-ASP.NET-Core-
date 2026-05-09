using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Interfaces;
using SmartCommunity.Infrastructure.Data;

namespace SmartCommunity.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IUserRepository Users { get; }
        public IOrderRepository Orders { get; }
        public IHealthDataRepository HealthData { get; }
        public IAlarmRepository Alarms { get; }
        public IGenericRepository<ElderlyProfile> ElderlyProfiles { get; }
        public IGenericRepository<FamilyRelation> FamilyRelations { get; }
        public IGenericRepository<ServiceItem> ServiceItems { get; }
        public IGenericRepository<SafetyZone> SafetyZones { get; }
        public IGenericRepository<OperationLog> OperationLogs { get; }
        public IGenericRepository<WorkerSchedule> WorkerSchedules { get; }
        public IGenericRepository<ChatMessage> ChatMessages { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Users = new UserRepository(context);
            Orders = new OrderRepository(context);
            HealthData = new HealthDataRepository(context);
            Alarms = new AlarmRepository(context);
            ElderlyProfiles = new GenericRepository<ElderlyProfile>(context);
            FamilyRelations = new GenericRepository<FamilyRelation>(context);
            ServiceItems = new GenericRepository<ServiceItem>(context);
            SafetyZones = new GenericRepository<SafetyZone>(context);
            OperationLogs = new GenericRepository<OperationLog>(context);
            WorkerSchedules = new GenericRepository<WorkerSchedule>(context);
            ChatMessages = new GenericRepository<ChatMessage>(context);
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}
