namespace GymManagementSystem.Application.DTOs.InBody;

public class CreateInBodyRecordDto
{
    public Guid MemberId { get; set; }
    public decimal? Weight { get; set; }
    public decimal? Height { get; set; }
    public decimal? BodyFatPercentage { get; set; }
    public decimal? MuscleMass { get; set; }
    public string? Notes { get; set; }
}
