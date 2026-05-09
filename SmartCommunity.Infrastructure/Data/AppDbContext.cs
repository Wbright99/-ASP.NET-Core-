using Microsoft.EntityFrameworkCore;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Enums;

namespace SmartCommunity.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<ElderlyProfile> ElderlyProfiles => Set<ElderlyProfile>();
        public DbSet<FamilyRelation> FamilyRelations => Set<FamilyRelation>();
        public DbSet<ServiceItem> ServiceItems => Set<ServiceItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<HealthData> HealthData => Set<HealthData>();
        public DbSet<Alarm> Alarms => Set<Alarm>();
        public DbSet<SafetyZone> SafetyZones => Set<SafetyZone>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRoleEntity> UserRoles => Set<UserRoleEntity>();
        public DbSet<OperationLog> OperationLogs => Set<OperationLog>();
        public DbSet<WorkerSchedule> WorkerSchedules => Set<WorkerSchedule>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Phone);
                entity.Property(e => e.Username).HasMaxLength(50);
                entity.Property(e => e.PasswordHash).HasMaxLength(200);
                entity.Property(e => e.RealName).HasMaxLength(50);
                entity.Property(e => e.Phone).HasMaxLength(20);
            });

            // ElderlyProfile
            modelBuilder.Entity<ElderlyProfile>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId).IsUnique();
                entity.HasOne(e => e.User).WithOne(u => u.ElderlyProfile)
                      .HasForeignKey<ElderlyProfile>(e => e.UserId);
                entity.Property(e => e.IdCard).HasMaxLength(20);
            });

            // FamilyRelation
            modelBuilder.Entity<FamilyRelation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.FamilyUser).WithMany(u => u.AsFamilyRelations)
                      .HasForeignKey(e => e.FamilyUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.ElderlyUser).WithMany(u => u.AsElderlyRelations)
                      .HasForeignKey(e => e.ElderlyUserId).OnDelete(DeleteBehavior.Restrict);
            });

            // ServiceItem
            modelBuilder.Entity<ServiceItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Name).HasMaxLength(100);
            });

            // Order
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.OrderNo).IsUnique();
                entity.HasOne(e => e.ServiceItem).WithMany(s => s.Orders)
                      .HasForeignKey(e => e.ServiceItemId);
                entity.HasOne(e => e.User).WithMany(u => u.CreatedOrders)
                      .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Worker).WithMany(u => u.WorkerOrders)
                      .HasForeignKey(e => e.WorkerId).OnDelete(DeleteBehavior.Restrict);
                entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");
                entity.Property(e => e.OrderNo).HasMaxLength(30);
            });

            // HealthData
            modelBuilder.Entity<HealthData>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.ElderlyId, e.RecordTime });
                entity.HasOne(e => e.Elderly).WithMany(ep => ep.HealthData)
                      .HasForeignKey(e => e.ElderlyId);
                entity.Property(e => e.HeartRate).HasColumnType("decimal(6,1)");
                entity.Property(e => e.BloodPressureHigh).HasColumnType("decimal(6,1)");
                entity.Property(e => e.BloodPressureLow).HasColumnType("decimal(6,1)");
                entity.Property(e => e.BloodSugar).HasColumnType("decimal(6,1)");
                entity.Property(e => e.BodyTemperature).HasColumnType("decimal(4,1)");
                entity.Property(e => e.BloodOxygen).HasColumnType("decimal(5,1)");
                entity.Property(e => e.Weight).HasColumnType("decimal(5,1)");
            });

            // Alarm
            modelBuilder.Entity<Alarm>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId);
                entity.HasOne(e => e.User).WithMany(u => u.Alarms)
                      .HasForeignKey(e => e.UserId);
            });

            // SafetyZone
            modelBuilder.Entity<SafetyZone>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Elderly).WithMany(ep => ep.SafetyZones)
                      .HasForeignKey(e => e.ElderlyId);
            });

            // Role
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // UserRoleEntity
            modelBuilder.Entity<UserRoleEntity>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.User).WithMany()
                      .HasForeignKey(e => e.UserId);
                entity.HasOne(e => e.Role).WithMany(r => r.UserRoles)
                      .HasForeignKey(e => e.RoleId);
            });

            // OperationLog
            modelBuilder.Entity<OperationLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.CreatedAt);
            });

            // WorkerSchedule
            modelBuilder.Entity<WorkerSchedule>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Worker).WithMany()
                      .HasForeignKey(e => e.WorkerId);
            });

            // ChatMessage
            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.SenderId, e.ReceiverId });
                entity.HasIndex(e => e.CreatedAt);
                entity.HasOne(e => e.Sender).WithMany()
                      .HasForeignKey(e => e.SenderId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Receiver).WithMany()
                      .HasForeignKey(e => e.ReceiverId).OnDelete(DeleteBehavior.Restrict);
            });

            // 种子数据
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // 默认密码均为: 123456
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    RealName = "系统管理员",
                    Phone = "13800000000",
                    Role = Core.Enums.UserRole.Admin,
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new User
                {
                    Id = 2,
                    Username = "elderly1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    RealName = "张大爷",
                    Phone = "13900000001",
                    Role = Core.Enums.UserRole.Elderly,
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new User
                {
                    Id = 3,
                    Username = "elderly2",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    RealName = "李奶奶",
                    Phone = "13900000002",
                    Role = Core.Enums.UserRole.Elderly,
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new User
                {
                    Id = 4,
                    Username = "family1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    RealName = "张小明",
                    Phone = "13900000003",
                    Role = Core.Enums.UserRole.Family,
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new User
                {
                    Id = 5,
                    Username = "worker1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    RealName = "王护工",
                    Phone = "13900000004",
                    Role = Core.Enums.UserRole.Worker,
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new User
                {
                    Id = 6,
                    Username = "worker2",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    RealName = "赵护士",
                    Phone = "13900000005",
                    Role = Core.Enums.UserRole.Worker,
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );

            // 老人档案种子数据
            modelBuilder.Entity<SmartCommunity.Core.Entities.ElderlyProfile>().HasData(
                new SmartCommunity.Core.Entities.ElderlyProfile
                {
                    Id = 1,
                    UserId = 2,
                    IdCard = "110101195001011234",
                    Birthday = new DateTime(1950, 1, 1),
                    Gender = "男",
                    Address = "北京市朝阳区幸福小区1号楼101",
                    MedicalHistory = "高血压、糖尿病",
                    InviteCode = "ABC123",
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new SmartCommunity.Core.Entities.ElderlyProfile
                {
                    Id = 2,
                    UserId = 3,
                    IdCard = "110101194805052345",
                    Birthday = new DateTime(1948, 5, 5),
                    Gender = "女",
                    Address = "北京市海淀区温馨花园3号楼202",
                    MedicalHistory = "关节炎",
                    InviteCode = "DEF456",
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );

            // 家属-老人关系种子数据
            modelBuilder.Entity<SmartCommunity.Core.Entities.FamilyRelation>().HasData(
                new SmartCommunity.Core.Entities.FamilyRelation
                {
                    Id = 1,
                    FamilyUserId = 4,
                    ElderlyUserId = 2,
                    Relation = "儿子",
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );

            // 默认角色
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "管理员", Description = "系统管理员", Permissions = "all", CreatedAt = new DateTime(2024, 1, 1) },
                new Role { Id = 2, Name = "老人", Description = "老人用户", Permissions = "elderly", CreatedAt = new DateTime(2024, 1, 1) },
                new Role { Id = 3, Name = "家属", Description = "家属用户", Permissions = "family", CreatedAt = new DateTime(2024, 1, 1) },
                new Role { Id = 4, Name = "服务人员", Description = "社区服务人员", Permissions = "worker", CreatedAt = new DateTime(2024, 1, 1) }
            );

            // 默认服务项目
            modelBuilder.Entity<ServiceItem>().HasData(
                new ServiceItem { Id = 1, Name = "日常照料", Description = "提供日常生活照料服务，包括起居饮食协助", Category = "照料", Icon = "manager-o", Price = 50, Duration = 60, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
                new ServiceItem { Id = 2, Name = "健康检查", Description = "基础健康指标检测，含血压血糖心率", Category = "健康", Icon = "like-o", Price = 80, Duration = 30, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
                new ServiceItem { Id = 3, Name = "康复理疗", Description = "专业康复理疗服务，缓解关节疼痛", Category = "医疗", Icon = "smile-o", Price = 120, Duration = 90, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
                new ServiceItem { Id = 4, Name = "送餐服务", Description = "营养餐食配送上门，荤素搭配合理", Category = "餐饮", Icon = "shop-o", Price = 30, Duration = 30, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
                new ServiceItem { Id = 5, Name = "家政清洁", Description = "家庭清洁整理服务，保持居住环境卫生", Category = "家政", Icon = "brush-o", Price = 60, Duration = 120, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
                new ServiceItem { Id = 6, Name = "陪伴聊天", Description = "心理陪伴与交流，排解孤独感", Category = "心理", Icon = "chat-o", Price = 40, Duration = 60, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) }
            );

            // 种子订单数据
            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, OrderNo = "20240501001", ServiceItemId = 1, UserId = 2, WorkerId = 5, Status = OrderStatus.Completed, PayStatus = PayStatus.Paid, Amount = 50, ServiceTime = new DateTime(2024, 5, 1, 9, 0, 0), ServiceAddress = "北京市朝阳区幸福小区1号楼101", CheckInTime = new DateTime(2024, 5, 1, 9, 10, 0), CheckOutTime = new DateTime(2024, 5, 1, 10, 10, 0), Rating = 5, RatingContent = "很好", CreatedAt = new DateTime(2024, 5, 1) },
                new Order { Id = 2, OrderNo = "20240502001", ServiceItemId = 2, UserId = 2, WorkerId = 6, Status = OrderStatus.Rated, PayStatus = PayStatus.Paid, Amount = 80, ServiceTime = new DateTime(2024, 5, 2, 14, 0, 0), ServiceAddress = "北京市朝阳区幸福小区1号楼101", CheckInTime = new DateTime(2024, 5, 2, 14, 5, 0), CheckOutTime = new DateTime(2024, 5, 2, 14, 35, 0), Rating = 4, RatingContent = "检查很仔细", CreatedAt = new DateTime(2024, 5, 2) },
                new Order { Id = 3, OrderNo = "20240503001", ServiceItemId = 3, UserId = 3, WorkerId = 5, Status = OrderStatus.Completed, PayStatus = PayStatus.Paid, Amount = 120, ServiceTime = new DateTime(2024, 5, 3, 10, 0, 0), ServiceAddress = "北京市海淀区温馨花园3号楼202", CheckInTime = new DateTime(2024, 5, 3, 10, 15, 0), CheckOutTime = new DateTime(2024, 5, 3, 11, 45, 0), CreatedAt = new DateTime(2024, 5, 3) },
                new Order { Id = 4, OrderNo = "20240505001", ServiceItemId = 4, UserId = 2, BookedBy = 4, WorkerId = 6, Status = OrderStatus.Completed, PayStatus = PayStatus.Paid, Amount = 30, ServiceTime = new DateTime(2024, 5, 5, 11, 30, 0), ServiceAddress = "北京市朝阳区幸福小区1号楼101", CheckInTime = new DateTime(2024, 5, 5, 11, 35, 0), CheckOutTime = new DateTime(2024, 5, 5, 12, 5, 0), CreatedAt = new DateTime(2024, 5, 5) },
                new Order { Id = 5, OrderNo = "20240506001", ServiceItemId = 5, UserId = 3, WorkerId = 5, Status = OrderStatus.InProgress, PayStatus = PayStatus.Unpaid, Amount = 60, ServiceTime = new DateTime(2024, 5, 6, 9, 0, 0), ServiceAddress = "北京市海淀区温馨花园3号楼202", CheckInTime = new DateTime(2024, 5, 6, 9, 10, 0), CreatedAt = new DateTime(2024, 5, 6) },
                new Order { Id = 6, OrderNo = "20240507001", ServiceItemId = 6, UserId = 2, WorkerId = 6, Status = OrderStatus.Accepted, PayStatus = PayStatus.Unpaid, Amount = 40, ServiceTime = new DateTime(2024, 5, 7, 15, 0, 0), ServiceAddress = "北京市朝阳区幸福小区1号楼101", CreatedAt = new DateTime(2024, 5, 7) },
                new Order { Id = 7, OrderNo = "20240508001", ServiceItemId = 1, UserId = 3, Status = OrderStatus.Pending, PayStatus = PayStatus.Unpaid, Amount = 50, ServiceTime = new DateTime(2024, 5, 8, 9, 0, 0), ServiceAddress = "北京市海淀区温馨花园3号楼202", CreatedAt = new DateTime(2024, 5, 8) },
                new Order { Id = 8, OrderNo = "20240508002", ServiceItemId = 2, UserId = 2, BookedBy = 4, Status = OrderStatus.Pending, PayStatus = PayStatus.Unpaid, Amount = 80, ServiceTime = new DateTime(2024, 5, 8, 10, 0, 0), ServiceAddress = "北京市朝阳区幸福小区1号楼101", CreatedAt = new DateTime(2024, 5, 8) },
                new Order { Id = 9, OrderNo = "20240430001", ServiceItemId = 4, UserId = 2, WorkerId = 5, Status = OrderStatus.Rated, PayStatus = PayStatus.Paid, Amount = 30, ServiceTime = new DateTime(2024, 4, 30, 12, 0, 0), ServiceAddress = "北京市朝阳区幸福小区1号楼101", CheckInTime = new DateTime(2024, 4, 30, 12, 5, 0), CheckOutTime = new DateTime(2024, 4, 30, 12, 35, 0), Rating = 5, RatingContent = "送餐很及时", CreatedAt = new DateTime(2024, 4, 30) },
                new Order { Id = 10, OrderNo = "20240429001", ServiceItemId = 3, UserId = 3, WorkerId = 6, Status = OrderStatus.Completed, PayStatus = PayStatus.Paid, Amount = 120, ServiceTime = new DateTime(2024, 4, 29, 14, 0, 0), ServiceAddress = "北京市海淀区温馨花园3号楼202", CheckInTime = new DateTime(2024, 4, 29, 14, 10, 0), CheckOutTime = new DateTime(2024, 4, 29, 15, 40, 0), CreatedAt = new DateTime(2024, 4, 29) }
            );

            // 种子告警数据
            modelBuilder.Entity<Alarm>().HasData(
                new Alarm { Id = 1, UserId = 2, AlarmType = AlarmType.SOS, AlarmLevel = AlarmLevel.Critical, Title = "SOS紧急呼叫", Content = "张大爷触发SOS紧急呼叫", Location = "北京市朝阳区幸福小区1号楼101", IsHandled = false, CreatedAt = new DateTime(2024, 5, 7, 22, 30, 0) },
                new Alarm { Id = 2, UserId = 3, AlarmType = AlarmType.HealthAbnormal, AlarmLevel = AlarmLevel.Warning, Title = "血压异常", Content = "李奶奶血压偏高：160/95mmHg", Location = "北京市海淀区温馨花园3号楼202", IsHandled = true, HandlerRemark = "已通知家属并建议就医", HandledAt = new DateTime(2024, 5, 6, 10, 0, 0), CreatedAt = new DateTime(2024, 5, 6, 8, 0, 0) }
            );

            // 种子健康数据
            modelBuilder.Entity<HealthData>().HasData(
                new HealthData { Id = 1, ElderlyId = 1, HeartRate = 72, BloodPressureHigh = 130, BloodPressureLow = 85, BloodSugar = 5.6m, BodyTemperature = 36.5m, BloodOxygen = 98, Weight = 68, RecordTime = new DateTime(2024, 5, 7, 8, 0, 0), CreatedAt = new DateTime(2024, 5, 7, 8, 0, 0) },
                new HealthData { Id = 2, ElderlyId = 1, HeartRate = 75, BloodPressureHigh = 135, BloodPressureLow = 88, BloodSugar = 6.1m, BodyTemperature = 36.4m, BloodOxygen = 97, Weight = 68.2m, RecordTime = new DateTime(2024, 5, 6, 8, 0, 0), CreatedAt = new DateTime(2024, 5, 6, 8, 0, 0) },
                new HealthData { Id = 3, ElderlyId = 2, HeartRate = 68, BloodPressureHigh = 125, BloodPressureLow = 80, BloodSugar = 5.2m, BodyTemperature = 36.6m, BloodOxygen = 99, Weight = 55, RecordTime = new DateTime(2024, 5, 7, 9, 0, 0), CreatedAt = new DateTime(2024, 5, 7, 9, 0, 0) },
                new HealthData { Id = 4, ElderlyId = 2, HeartRate = 70, BloodPressureHigh = 128, BloodPressureLow = 82, BloodSugar = 5.4m, BodyTemperature = 36.5m, BloodOxygen = 98, Weight = 54.8m, RecordTime = new DateTime(2024, 5, 5, 9, 0, 0), CreatedAt = new DateTime(2024, 5, 5, 9, 0, 0) }
            );
        }
    }
}
