using GymManagementSystem.Application.DTOs.Subscriptions;

namespace GymManagementSystem.Application.Interfaces;

public interface ISubscriptionService
{
    Task<List<SubscriptionDto>> GetAllAsync();
    Task<SubscriptionDto?> GetByIdAsync(Guid id);
    Task<SubscriptionDto> CreateAsync(CreateSubscriptionDto dto);
    Task<SubscriptionDto> RenewAsync(Guid subscriptionId, DateTime startDate);
    Task<SubscriptionDto> FreezeAsync(Guid subscriptionId, int days, string approvedBy, bool managerApproved);
    Task<SubscriptionDto> UnfreezeAsync(Guid subscriptionId);
    Task<List<SubscriptionDto>> GetExpiringAsync(int withinDays = 3);
    Task<bool> CancelAsync(Guid subscriptionId);
    Task<SubscriptionDto> ConsumeSessionAsync(Guid subscriptionId);
}
