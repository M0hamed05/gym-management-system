using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Text.Json;

using GymManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IHttpContextAccessor httpContextAccessor)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<MembershipPlan> MembershipPlans => Set<MembershipPlan>();
    public DbSet<MemberSubscription> MemberSubscriptions => Set<MemberSubscription>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<TrainerAssignment> TrainerAssignments => Set<TrainerAssignment>();
    public DbSet<TrainerNote> TrainerNotes => Set<TrainerNote>();
    public DbSet<InBodyRecord> InBodyRecords => Set<InBodyRecord>();
    public DbSet<InjuryRecord> InjuryRecords => Set<InjuryRecord>();
    public DbSet<DeskRequest> DeskRequests => Set<DeskRequest>();
    public DbSet<ProductQna> ProductQnas => Set<ProductQna>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();

    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();

    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseInvoice> PurchaseInvoices => Set<PurchaseInvoice>();
    public DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems => Set<PurchaseInvoiceItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    public DbSet<SaleReturn> SaleReturns => Set<SaleReturn>();
    public DbSet<SaleReturnItem> SaleReturnItems => Set<SaleReturnItem>();

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<PayrollPayment> PayrollPayments => Set<PayrollPayment>();
    public DbSet<CashShift> CashShifts => Set<CashShift>();
    public DbSet<CashTransaction> CashTransactions => Set<CashTransaction>();

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        var newSales = ChangeTracker.Entries<Sale>()
            .Where(e => e.State == EntityState.Added)
            .Select(e => e.Entity)
            .ToList();
        foreach (var sale in newSales)
        {
            if (sale.PaidAmount > 0 &&
                !ChangeTracker.Entries<CashTransaction>().Any(e =>
                    e.Entity.SourceType == "Sale" &&
                    e.Entity.ReferenceId == sale.Id.ToString()))
            {
                CashTransactions.Add(new CashTransaction
                {
                    Type = "Income",
                    Category = "ProductSale",
                    Description = "Product sale - " + sale.InvoiceNumber,
                    Amount = sale.PaidAmount,
                    TransactionDate = sale.SaleDate,
                    SourceType = "Sale",
                    ReferenceId = sale.Id.ToString()
                });
            }
        }
        var httpUser = _httpContextAccessor.HttpContext?.User;
        var userId = httpUser?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userName = httpUser?.Identity?.Name;
        var entries = ChangeTracker.Entries()
            .Where(entry =>
                entry.Entity is not AuditLog &&
                !(entry.Metadata.ClrType.Namespace?.StartsWith(
                    "Microsoft.AspNetCore.Identity",
                    StringComparison.Ordinal) ?? false) &&
                (entry.State == EntityState.Added ||
                 entry.State == EntityState.Modified ||
                 entry.State == EntityState.Deleted))
            .ToList();
        var auditLogs = new List<AuditLog>();
        foreach (var entry in entries)
        {
            var action = entry.State switch
            {
                EntityState.Added => "Create",
                EntityState.Modified => "Update",
                EntityState.Deleted => "Delete",
                _ => null
            };
            if (action == null)
                continue;
            var primaryKey = entry.Properties
                .FirstOrDefault(property => property.Metadata.IsPrimaryKey());
            var entityId = primaryKey?.CurrentValue?.ToString()
                ?? primaryKey?.OriginalValue?.ToString()
                ?? "Unknown";
            var oldValues = new Dictionary<string, object?>();
            var newValues = new Dictionary<string, object?>();
            foreach (var property in entry.Properties)
            {
                var propertyName = property.Metadata.Name;
                if (new[]
                {
                    "Password",
                    "PasswordHash",
                    "SecurityStamp",
                    "ConcurrencyStamp",
                    "AuthenticatorKey",
                    "RecoveryCodes"
                }.Contains(propertyName, StringComparer.OrdinalIgnoreCase))
                    continue;
                if (property.Metadata.IsPrimaryKey())
                    continue;
                if (entry.State == EntityState.Added)
                {
                    newValues[propertyName] = property.CurrentValue;
                }
                else if (entry.State == EntityState.Deleted)
                {
                    oldValues[propertyName] = property.OriginalValue;
                }
                else if (property.IsModified)
                {
                    oldValues[propertyName] = property.OriginalValue;
                    newValues[propertyName] = property.CurrentValue;
                }
            }
            auditLogs.Add(new AuditLog
            {
                UserId = userId,
                UserName = userName,
                Action = action,
                EntityName = entry.Metadata.ClrType.Name,
                EntityId = entityId,
                OldValues = oldValues.Count > 0
                    ? JsonSerializer.Serialize(oldValues)
                    : null,
                NewValues = newValues.Count > 0
                    ? JsonSerializer.Serialize(newValues)
                    : null,
                OccurredAt = DateTime.UtcNow
            });
        }
        if (auditLogs.Count > 0)
            AuditLogs.AddRange(auditLogs);
        return await base.SaveChangesAsync(cancellationToken);
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);        // Audit Logs
        builder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.UserId).HasMaxLength(450);
            entity.Property(x => x.UserName).HasMaxLength(256);
            entity.Property(x => x.Action).HasMaxLength(20).IsRequired();
            entity.Property(x => x.EntityName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.EntityId).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.OccurredAt);
            entity.HasIndex(x => x.EntityName);
            entity.HasIndex(x => x.UserId);
        });

        // Members
        builder.Entity<Member>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(150);
            entity.Property(x => x.IdentityUserId).HasMaxLength(450);
            entity.Property(x => x.Barcode).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.Phone).IsUnique();
            entity.HasIndex(x => x.Barcode).IsUnique();
            entity.HasIndex(x => x.IdentityUserId)
                .IsUnique()
                .HasFilter("[IdentityUserId] IS NOT NULL");
            entity.HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(x => x.IdentityUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Membership Plans
        builder.Entity<MembershipPlan>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.Property(x => x.Price).HasPrecision(18, 2);
        });

        // Member Subscriptions
        builder.Entity<MemberSubscription>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Member)
                .WithMany(x => x.Subscriptions)
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.MembershipPlan)
                .WithMany(x => x.Subscriptions)
                .HasForeignKey(x => x.MembershipPlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Trainers
        builder.Entity<Trainer>(entity =>
{
    entity.HasKey(x => x.Id);
    entity.Property(x => x.FullName).HasMaxLength(150).IsRequired();
    entity.Property(x => x.Phone).HasMaxLength(20).IsRequired();
    entity.Property(x => x.Email).HasMaxLength(150);
    entity.HasIndex(x => x.Phone).IsUnique();
    entity.HasIndex(x => x.IdentityUserId).IsUnique().HasFilter("[IdentityUserId] IS NOT NULL");
    entity.HasIndex(x => x.EmployeeId).IsUnique();
    entity.HasOne<IdentityUser>()
        .WithMany()
        .HasForeignKey(x => x.IdentityUserId)
        .OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(x => x.Employee)
        .WithOne()
        .HasForeignKey<Trainer>(x => x.EmployeeId)
        .OnDelete(DeleteBehavior.Restrict);
});

        // Trainer Assignments
        builder.Entity<TrainerAssignment>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Member)
                .WithMany()
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Trainer)
                .WithMany(x => x.Assignments)
                .HasForeignKey(x => x.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.MemberId)
                .IsUnique()
                .HasFilter("[IsActive] = 1");

            entity.HasIndex(x => x.TrainerId);
        });

        // Trainer Notes
        builder.Entity<TrainerNote>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Content).HasMaxLength(2000).IsRequired();

            entity.HasOne(x => x.Member)
                .WithMany()
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Trainer)
                .WithMany()
                .HasForeignKey(x => x.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // InBody Records
        builder.Entity<InBodyRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Weight).HasPrecision(6, 2);
            entity.Property(x => x.Height).HasPrecision(5, 2);
            entity.Property(x => x.BodyFatPercentage).HasPrecision(5, 2);
            entity.Property(x => x.MuscleMass).HasPrecision(6, 2);
            entity.Property(x => x.BMI).HasPrecision(5, 2);
            entity.Property(x => x.Notes).HasMaxLength(1000);

            entity.HasOne(x => x.Member)
                .WithMany()
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Attendance
        builder.Entity<AttendanceRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Notes).HasMaxLength(500);

            entity.HasOne(x => x.Member)
                .WithMany()
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.MemberId, x.AttendanceDate })
                .IsUnique();
        });

        // Product Categories
        builder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500);

            entity.HasMany(x => x.Products)
                .WithOne(x => x.Category)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Products
        builder.Entity<Product>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.Property(x => x.Barcode).HasMaxLength(100);
            entity.Property(x => x.PurchasePrice).HasPrecision(18, 2);
            entity.Property(x => x.SellingPrice).HasPrecision(18, 2);

            entity.HasIndex(x => x.Barcode)
                .IsUnique()
                .HasFilter("[Barcode] IS NOT NULL");
        });

        // Sales
        builder.Entity<Sale>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.InvoiceNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.SubTotal).HasPrecision(18, 2);
            entity.Property(x => x.Discount).HasPrecision(18, 2);
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
            entity.Property(x => x.PaidAmount).HasPrecision(18, 2);
            entity.Property(x => x.PaymentMethod).HasMaxLength(30).IsRequired();

            entity.HasIndex(x => x.InvoiceNumber).IsUnique();
            entity.HasIndex(x => x.MemberId);
            entity.HasOne(x => x.Member).WithMany().HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(x => x.Items)
                .WithOne(x => x.Sale)
                .HasForeignKey(x => x.SaleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Sale Items
        builder.Entity<SaleItem>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.Property(x => x.TotalPrice).HasPrecision(18, 2);

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Suppliers
        builder.Entity<Supplier>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(20);
            entity.Property(x => x.Email).HasMaxLength(150);
            entity.Property(x => x.Address).HasMaxLength(500);
        });

        // Purchase Invoices
        builder.Entity<PurchaseInvoice>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.InvoiceNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2);

            entity.HasIndex(x => x.InvoiceNumber).IsUnique();

            entity.HasOne(x => x.Supplier)
                .WithMany(x => x.PurchaseInvoices)
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(x => x.Items)
                .WithOne(x => x.PurchaseInvoice)
                .HasForeignKey(x => x.PurchaseInvoiceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Purchase Invoice Items
        builder.Entity<PurchaseInvoiceItem>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.UnitCost).HasPrecision(18, 2);
            entity.Property(x => x.TotalCost).HasPrecision(18, 2);

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Stock Movements
        builder.Entity<StockMovement>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.MovementType).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ReferenceNumber).HasMaxLength(100);
            entity.Property(x => x.Notes).HasMaxLength(500);

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.ProductId);
            entity.HasIndex(x => x.MovementDate);
        });

        // Sale Returns
        builder.Entity<SaleReturn>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ReturnNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.TotalRefundAmount).HasPrecision(18, 2);
            entity.Property(x => x.Reason).HasMaxLength(500);

            entity.HasIndex(x => x.ReturnNumber).IsUnique();

            entity.HasOne(x => x.Sale)
                .WithMany()
                .HasForeignKey(x => x.SaleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(x => x.Items)
                .WithOne(x => x.SaleReturn)
                .HasForeignKey(x => x.SaleReturnId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Sale Return Items
        builder.Entity<SaleReturnItem>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.UnitRefundAmount).HasPrecision(18, 2);
            entity.Property(x => x.TotalRefundAmount).HasPrecision(18, 2);

            entity.HasOne(x => x.SaleItem)
                .WithMany()
                .HasForeignKey(x => x.SaleItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        // Financial decimal precision
        builder.Entity<Employee>(entity =>
        {
            entity.Property(x => x.BaseSalary).HasPrecision(18, 2);
            entity.Property(x => x.IdentityUserId).HasMaxLength(450);
            entity.HasIndex(x => x.IdentityUserId).IsUnique()
                .HasFilter("[IdentityUserId] IS NOT NULL");
            entity.HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(x => x.IdentityUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Expense>(entity =>
        {
            entity.Property(x => x.Amount).HasPrecision(18, 2);
        });

        builder.Entity<PayrollPayment>(entity =>
        {
            entity.Property(x => x.Amount).HasPrecision(18, 2);
        });

        builder.Entity<CashShift>(entity =>
        {
            entity.Property(x => x.OpeningBalance).HasPrecision(18, 2);
            entity.Property(x => x.ExpectedClosingBalance).HasPrecision(18, 2);
            entity.Property(x => x.ActualClosingBalance).HasPrecision(18, 2);
            entity.Property(x => x.Difference).HasPrecision(18, 2);
        });

        builder.Entity<CashTransaction>(entity =>
        {
            entity.Property(x => x.Amount).HasPrecision(18, 2);
        });

        builder.Entity<MemberSubscription>(entity =>
        {
            entity.Property(x => x.ApprovedDiscountAmount).HasPrecision(18, 2);
        });
        builder.Entity<InjuryRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Description).HasMaxLength(2000).IsRequired();
            entity.Property(x => x.TreatmentNotes).HasMaxLength(2000);
            entity.HasOne(x => x.Member)
                .WithMany()
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Trainer)
                .WithMany()
                .HasForeignKey(x => x.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.MemberId);
            entity.HasIndex(x => x.Status);
        });

        builder.Entity<DeskRequest>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RequestedByName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.RequestedByRole).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ResolvedByName).HasMaxLength(150);
            entity.Property(x => x.Reason).HasMaxLength(1000);
            entity.Property(x => x.ResolutionNote).HasMaxLength(1000);
            entity.Property(x => x.DiscountAmount).HasPrecision(18, 2);
            entity.HasOne(x => x.Member).WithMany().HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Subscription).WithMany().HasForeignKey(x => x.SubscriptionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.Status);
            entity.HasIndex(x => x.MemberId);
            entity.HasIndex(x => x.CreatedAt);
        });
        builder.Entity<ProductQna>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Question).HasMaxLength(500).IsRequired();
            entity.Property(x => x.Answer).HasMaxLength(2000).IsRequired();
            entity.Property(x => x.CreatedByName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.CreatedByRole).HasMaxLength(50).IsRequired();
            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(x => x.ProductId);
            entity.HasIndex(x => x.IsActive);
        });
    }
}






