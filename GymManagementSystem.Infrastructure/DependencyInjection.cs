using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Infrastructure.Services;

namespace GymManagementSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductQnaService, ProductQnaService>();
        services.AddScoped<IProductCategoryService, ProductCategoryService>();
        services.AddScoped<ISaleService, SaleService>();
        services.AddScoped<IPurchaseInvoiceService, PurchaseInvoiceService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<ISaleReturnService, SaleReturnService>();
        services.AddScoped<IStockMovementService, StockMovementService>();

            services.AddScoped<IMemberService, MemberService>();

            services.AddScoped<IMembershipPlanService, MembershipPlanService>();

            services.AddScoped<ISubscriptionService, SubscriptionService>();

        services.AddScoped<IAttendanceService, AttendanceService>();

        services.AddScoped<ITrainerService, TrainerService>();

        services.AddScoped<IInBodyService, InBodyService>();
        services.AddScoped<IInjuryService, InjuryService>();
        services.AddScoped<IDeskRequestService, DeskRequestService>();

        services.AddScoped<IFinanceService, FinanceService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IPayrollService, PayrollService>();
        services.AddScoped<ICashShiftService, CashShiftService>();
        return services;
    }
}






