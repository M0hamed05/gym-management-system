namespace GymManagementSystem.Domain.Entities;

public class InBodyRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid MemberId { get; set; }

    public Member Member { get; set; } = null!;

    public DateTime MeasurementDate { get; set; } = DateTime.UtcNow;

    public decimal? Weight { get; set; }

    public decimal? Height { get; set; }

    public decimal? BodyFatPercentage { get; set; }

    public decimal? MuscleMass { get; set; }

    public decimal? BMI { get; set; }

    public string? Notes { get; set; }
}
