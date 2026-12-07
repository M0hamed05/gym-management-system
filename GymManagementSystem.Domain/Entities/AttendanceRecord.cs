namespace GymManagementSystem.Domain.Entities;

public class AttendanceRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid MemberId { get; set; }

    public Member Member { get; set; } = null!;

    public DateTime CheckInTime { get; set; } = DateTime.UtcNow;

    public DateTime? CheckOutTime { get; set; }

    public DateOnly AttendanceDate { get; set; }
        = DateOnly.FromDateTime(DateTime.UtcNow);

    public string? Notes { get; set; }
}
