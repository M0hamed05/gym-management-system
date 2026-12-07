using GymManagementSystem.Application.DTOs.Trainers;
using GymManagementSystem.Application.Interfaces;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Services;

public class TrainerService : ITrainerService
{
    private readonly ApplicationDbContext _context;

    public TrainerService(ApplicationDbContext context)
    {
        _context = context;
    }

    private static int AllowedMembers(int capacity)
        => (int)Math.Floor(capacity * 0.8m);

    private async Task<int> CurrentMembersAsync(Guid trainerId)
    {
        return await _context.TrainerAssignments
            .CountAsync(x => x.TrainerId == trainerId && x.IsActive);
    }

    private async Task<TrainerDto> MapTrainerAsync(Trainer trainer)
    {
        return new TrainerDto
        {
            Id = trainer.Id,
            FullName = trainer.FullName,
            Phone = trainer.Phone,
            Email = trainer.Email,
            MaxMembersCapacity = trainer.MaxMembersCapacity,
            AllowedMembers = AllowedMembers(trainer.MaxMembersCapacity),
            CurrentMembers = await CurrentMembersAsync(trainer.Id),
            IsActive = trainer.IsActive
        };
    }

    private static TrainerAssignmentDto MapAssignment(TrainerAssignment x)
    {
        return new TrainerAssignmentDto
        {
            Id = x.Id,
            MemberId = x.MemberId,
            MemberName = x.Member.FullName,
            TrainerId = x.TrainerId,
            TrainerName = x.Trainer.FullName,
            AssignedAt = x.AssignedAt,
            EndedAt = x.EndedAt,
            IsActive = x.IsActive
        };
    }

    private static TrainerNoteDto MapNote(TrainerNote x)
    {
        return new TrainerNoteDto
        {
            Id = x.Id,
            MemberId = x.MemberId,
            MemberName = x.Member.FullName,
            TrainerId = x.TrainerId,
            TrainerName = x.Trainer.FullName,
            Content = x.Content,
            CreatedAt = x.CreatedAt
        };
    }

    public async Task<List<TrainerDto>> GetAllAsync()
    {
        var trainers = await _context.Trainers
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .ToListAsync();

        var result = new List<TrainerDto>();
        foreach (var trainer in trainers)
            result.Add(await MapTrainerAsync(trainer));

        return result;
    }

    public async Task<TrainerDto?> GetByIdAsync(Guid id)
    {
        var trainer = await _context.Trainers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return trainer == null ? null : await MapTrainerAsync(trainer);
    }

    public async Task<TrainerDto> UpdateAsync(Guid id, UpdateTrainerDto dto)
    {
        var trainer = await _context.Trainers
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new KeyNotFoundException("Trainer not found.");
        if (string.IsNullOrWhiteSpace(dto.FullName) ||
            string.IsNullOrWhiteSpace(dto.Phone))
            throw new ArgumentException("Trainer name and phone are required.");
        if (dto.MaxMembersCapacity <= 0)
            throw new ArgumentException("Capacity must be greater than zero.");
        var phone = dto.Phone.Trim();
        if (await _context.Trainers.AnyAsync(x => x.Id != id && x.Phone == phone))
            throw new InvalidOperationException("This phone number is already registered.");
        if (await _context.Employees.AnyAsync(x =>
            x.Phone == phone && x.Id != trainer.EmployeeId))
            throw new InvalidOperationException("Another employee already uses this phone number.");
        if (AllowedMembers(dto.MaxMembersCapacity) <
            await CurrentMembersAsync(id))
            throw new InvalidOperationException(
                "New capacity is too low for the trainer's current assignments.");
        await using var transaction = await _context.Database.BeginTransactionAsync();
        if (trainer.Employee == null)
        {
            var employee = new Employee
            {
                FullName = dto.FullName.Trim(),
                Phone = phone,
                JobTitle = "Trainer",
                BaseSalary = 0,
                IdentityUserId = trainer.IdentityUserId,
                IsActive = trainer.IsActive
            };
            _context.Employees.Add(employee);
            trainer.Employee = employee;
        }
        else
        {
            trainer.Employee.FullName = dto.FullName.Trim();
            trainer.Employee.Phone = phone;
            trainer.Employee.JobTitle = "Trainer";
            trainer.Employee.IdentityUserId = trainer.IdentityUserId;
        }
        trainer.FullName = dto.FullName.Trim();
        trainer.Phone = phone;
        trainer.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        trainer.MaxMembersCapacity = dto.MaxMembersCapacity;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return await MapTrainerAsync(trainer);
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var trainer = await _context.Trainers
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (trainer == null) return false;
        if (await _context.TrainerAssignments.AnyAsync(
            x => x.TrainerId == id && x.IsActive))
            throw new InvalidOperationException(
                "Transfer active members before deactivating this trainer.");
        await using var transaction = await _context.Database.BeginTransactionAsync();
        trainer.IsActive = false;
        if (trainer.Employee != null)
            trainer.Employee.IsActive = false;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }

    public async Task<int> TransferMembersAsync(Guid sourceTrainerId, Guid targetTrainerId)
    {
        if (sourceTrainerId == targetTrainerId)
            throw new ArgumentException("Source and target trainers must differ.");
        var source = await _context.Trainers.FirstOrDefaultAsync(x => x.Id == sourceTrainerId)
            ?? throw new KeyNotFoundException("Source trainer not found.");
        var target = await _context.Trainers.FirstOrDefaultAsync(x => x.Id == targetTrainerId && x.IsActive)
            ?? throw new KeyNotFoundException("Active target trainer not found.");
        var assignments = await _context.TrainerAssignments
            .Where(x => x.TrainerId == sourceTrainerId && x.IsActive)
            .ToListAsync();
        if (assignments.Count == 0) return 0;
        var currentCount = await CurrentMembersAsync(targetTrainerId);
        var allowedCount = AllowedMembers(target.MaxMembersCapacity);
        if (currentCount + assignments.Count > allowedCount)
            throw new InvalidOperationException(
                "Target trainer does not have enough capacity under the 80% rule.");
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;
        foreach (var oldAssignment in assignments)
        {
            oldAssignment.IsActive = false;
            oldAssignment.EndedAt = now;
            _context.TrainerAssignments.Add(new TrainerAssignment
            {
                MemberId = oldAssignment.MemberId,
                TrainerId = targetTrainerId,
                AssignedAt = now,
                IsActive = true
            });
        }
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return assignments.Count;
    }    public async Task<TrainerAssignmentDto> AssignMemberAsync(
        Guid trainerId, Guid memberId)
    {
        var trainer = await _context.Trainers
            .FirstOrDefaultAsync(x => x.Id == trainerId && x.IsActive)
            ?? throw new KeyNotFoundException("Active trainer not found.");

        var member = await _context.Members
            .FirstOrDefaultAsync(x => x.Id == memberId && x.IsActive)
            ?? throw new KeyNotFoundException("Active member not found.");

        var current = await _context.TrainerAssignments
            .Include(x => x.Member)
            .Include(x => x.Trainer)
            .FirstOrDefaultAsync(x => x.MemberId == memberId && x.IsActive);

        if (current?.TrainerId == trainerId)
            return MapAssignment(current);

        var currentCount = await CurrentMembersAsync(trainerId);
        if (currentCount >= AllowedMembers(trainer.MaxMembersCapacity))
            throw new InvalidOperationException(
                "Trainer has reached 80% of the allowed member capacity.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        if (current != null)
        {
            current.IsActive = false;
            current.EndedAt = DateTime.UtcNow;
        }

        var assignment = new TrainerAssignment
        {
            MemberId = member.Id,
            TrainerId = trainer.Id,
            AssignedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.TrainerAssignments.Add(assignment);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        assignment.Member = member;
        assignment.Trainer = trainer;
        return MapAssignment(assignment);
    }

    public async Task<List<TrainerAssignmentDto>> GetAssignmentsAsync(Guid trainerId)
    {
        var assignments = await _context.TrainerAssignments
            .AsNoTracking()
            .Include(x => x.Member)
            .Include(x => x.Trainer)
            .Where(x => x.TrainerId == trainerId)
            .OrderByDescending(x => x.AssignedAt)
            .ToListAsync();

        return assignments.Select(MapAssignment).ToList();
    }

    public async Task<TrainerNoteDto> AddNoteAsync(AddTrainerNoteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Content))
            throw new ArgumentException("Note content is required.");

        var hasAssignment = await _context.TrainerAssignments
            .AnyAsync(x => x.MemberId == dto.MemberId &&
                           x.TrainerId == dto.TrainerId &&
                           x.IsActive);

        if (!hasAssignment)
            throw new InvalidOperationException(
                "Trainer is not currently assigned to this member.");

        var note = new TrainerNote
        {
            MemberId = dto.MemberId,
            TrainerId = dto.TrainerId,
            Content = dto.Content.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.TrainerNotes.Add(note);
        await _context.SaveChangesAsync();

        await _context.Entry(note).Reference(x => x.Member).LoadAsync();
        await _context.Entry(note).Reference(x => x.Trainer).LoadAsync();

        return MapNote(note);
    }

    public async Task<List<TrainerNoteDto>> GetMemberNotesAsync(Guid memberId)
    {
        var notes = await _context.TrainerNotes
            .AsNoTracking()
            .Include(x => x.Member)
            .Include(x => x.Trainer)
            .Where(x => x.MemberId == memberId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return notes.Select(MapNote).ToList();
    }
}
