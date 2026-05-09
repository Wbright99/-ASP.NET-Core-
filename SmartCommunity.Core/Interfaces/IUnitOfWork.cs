using SmartCommunity.Core.Entities;

namespace SmartCommunity.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IOrderRepository Orders { get; }
        IHealthDataRepository HealthData { get; }
        IAlarmRepository Alarms { get; }
        IGenericRepository<ElderlyProfile> ElderlyProfiles { get; }
        IGenericRepository<FamilyRelation> FamilyRelations { get; }
        IGenericRepository<ServiceItem> ServiceItems { get; }
        IGenericRepository<SafetyZone> SafetyZones { get; }
        IGenericRepository<OperationLog> OperationLogs { get; }
        IGenericRepository<WorkerSchedule> WorkerSchedules { get; }
        IGenericRepository<ChatMessage> ChatMessages { get; }
        Task<int> SaveChangesAsync();
    }
}
