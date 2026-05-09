using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Enums;

namespace SmartCommunity.Core.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<LoginResponse>> LoginAsync(LoginDto dto);
        Task<ApiResponse<UserDto>> RegisterAsync(RegisterDto dto);
    }

    public interface IUserService
    {
        Task<ApiResponse<UserDto>> GetByIdAsync(int id);
        Task<ApiResponse<PageResponse<UserDto>>> GetPagedAsync(UserRole? role, PageRequest request);
        Task<ApiResponse<UserDto>> UpdateAsync(int id, UserUpdateDto dto);
        Task<ApiResponse<object>> ChangePasswordAsync(int id, ChangePasswordDto dto);
        Task<ApiResponse<object>> ToggleActiveAsync(int id);
        Task<ApiResponse<object>> ResetPasswordAsync(int id, string newPassword);
        Task<ApiResponse<object>> DeleteUserAsync(int id);
    }

    public interface IElderlyService
    {
        Task<ApiResponse<ElderlyProfileDto>> GetByIdAsync(int id);
        Task<ApiResponse<ElderlyProfileDto>> GetByUserIdAsync(int userId);
        Task<ApiResponse<List<ElderlyProfileDto>>> GetAllAsync();
        Task<ApiResponse<ElderlyProfileDto>> CreateAsync(ElderlyProfileCreateDto dto);
        Task<ApiResponse<ElderlyProfileDto>> UpdateAsync(int id, ElderlyProfileCreateDto dto);
        Task<ApiResponse<FamilyRelationDto>> AddFamilyRelationAsync(FamilyRelationCreateDto dto);
        Task<ApiResponse<List<FamilyRelationDto>>> GetFamilyRelationsAsync(int elderlyUserId);
        Task<ApiResponse<List<ElderlyProfileDto>>> GetElderlyByFamilyAsync(int familyUserId);
        Task<ApiResponse<string>> GenerateInviteCodeAsync(int elderlyUserId);
        Task<ApiResponse<ElderlyProfileDto>> BindByInviteCodeAsync(int familyUserId, string inviteCode);
    }

    public interface IHealthService
    {
        Task<ApiResponse<HealthDataDto>> UploadAsync(HealthDataCreateDto dto);
        Task<ApiResponse<List<HealthDataDto>>> GetByElderlyIdAsync(int elderlyId, DateTime? start, DateTime? end);
        Task<ApiResponse<List<HealthStatsDto>>> GetStatsAsync(int elderlyId, int days);
        Task<ApiResponse<HealthDataDto>> GetLatestAsync(int elderlyId);
    }

    public interface IServiceItemService
    {
        Task<ApiResponse<PageResponse<ServiceItemDto>>> GetPagedAsync(string? category, PageRequest request);
        Task<ApiResponse<ServiceItemDto>> GetByIdAsync(int id);
        Task<ApiResponse<ServiceItemDto>> CreateAsync(ServiceItemCreateDto dto);
        Task<ApiResponse<ServiceItemDto>> UpdateAsync(int id, ServiceItemCreateDto dto);
        Task<ApiResponse<object>> ToggleActiveAsync(int id);
    }

    public interface IOrderService
    {
        Task<ApiResponse<OrderDto>> CreateAsync(int userId, OrderCreateDto dto);
        Task<ApiResponse<OrderDto>> GetByIdAsync(int id);
        Task<ApiResponse<PageResponse<OrderDto>>> GetPagedAsync(OrderStatus? status, PageRequest request);
        Task<ApiResponse<List<OrderDto>>> GetByUserIdAsync(int userId);
        Task<ApiResponse<List<OrderDto>>> GetByBookedByIdAsync(int bookedById);
        Task<ApiResponse<List<OrderDto>>> GetElderlyOrdersAsync(int familyUserId);
        Task<ApiResponse<List<OrderDto>>> GetByWorkerIdAsync(int workerId);
        Task<ApiResponse<List<OrderDto>>> GetAvailableAsync();
        Task<ApiResponse<OrderDto>> AssignAsync(int orderId, OrderAssignDto dto);
        Task<ApiResponse<OrderDto>> AcceptAsync(int orderId, int workerId);
        Task<ApiResponse<OrderDto>> CheckInAsync(int orderId, int workerId);
        Task<ApiResponse<OrderDto>> CheckOutAsync(int orderId, int workerId);
        Task<ApiResponse<OrderDto>> CompleteAsync(int orderId, int workerId, OrderCompleteDto dto);
        Task<ApiResponse<OrderDto>> CancelAsync(int orderId, int userId);
        Task<ApiResponse<OrderDto>> RateAsync(int orderId, int userId, OrderRateDto dto);
        Task<ApiResponse<object>> PayAsync(int orderId, int userId);
    }

    public interface IAlarmService
    {
        Task<ApiResponse<AlarmDto>> CreateAsync(AlarmCreateDto dto);
        Task<ApiResponse<List<AlarmDto>>> GetUnHandledAsync();
        Task<ApiResponse<List<AlarmDto>>> GetByUserIdAsync(int userId);
        Task<ApiResponse<AlarmDto>> HandleAsync(int alarmId, AlarmHandleDto dto);
        Task<ApiResponse<PageResponse<AlarmDto>>> GetPagedAsync(PageRequest request);
    }

    public interface ISafetyZoneService
    {
        Task<ApiResponse<SafetyZoneDto>> CreateAsync(SafetyZoneCreateDto dto);
        Task<ApiResponse<List<SafetyZoneDto>>> GetByElderlyIdAsync(int elderlyId);
        Task<ApiResponse<object>> ToggleActiveAsync(int id);
        Task<ApiResponse<object>> DeleteAsync(int id);
    }

    public interface IStatsService
    {
        Task<ApiResponse<DashboardDto>> GetDashboardAsync();
        Task<ApiResponse<List<OrderStatsDto>>> GetOrderStatsAsync(int days);
        Task<ApiResponse<List<WorkerIncomeDto>>> GetWorkerIncomeAsync();
        Task<ApiResponse<List<WorkRecordDto>>> GetWorkerRecordsAsync(int workerId);
    }

    public interface IChatService
    {
        Task<ApiResponse<ChatMessageDto>> SendMessageAsync(int senderId, ChatSendDto dto);
        Task<ApiResponse<List<ChatMessageDto>>> GetMessagesAsync(int userId, int contactId, int page = 1, int pageSize = 50);
        Task<ApiResponse<List<ConversationDto>>> GetConversationsAsync(int userId);
        Task<ApiResponse<List<ContactDto>>> GetContactsAsync(int userId);
        Task<ApiResponse<object>> MarkAsReadAsync(int userId, int contactId);
        Task<ApiResponse<int>> GetUnreadCountAsync(int userId);
    }
}
