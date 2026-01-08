using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OneView.Modules.HealthSafety.Core.DTOs;
using OneView.Modules.HealthSafety.Core.Entities;
using OneView.Modules.HealthSafety.Core.Enums;
using OneView.Modules.HealthSafety.Core.Interfaces;
using OneView.Modules.HealthSafety.Infrastructure.Data;

namespace OneView.Modules.HealthSafety.Infrastructure.Services;

/// <summary>
/// Incident service implementation
/// </summary>
public class IncidentService : IIncidentService
{
    private readonly HealthSafetyDbContext _context;
    private readonly ILogger<IncidentService> _logger;

    public IncidentService(
        HealthSafetyDbContext context,
        ILogger<IncidentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<IncidentListResponse>> GetIncidentsAsync(
        IncidentFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Incidents.AsQueryable();

        // Apply filters
        if (filter.Type.HasValue)
            query = query.Where(i => i.Type == filter.Type.Value);

        if (filter.Severity.HasValue)
            query = query.Where(i => i.Severity == filter.Severity.Value);

        if (filter.Status.HasValue)
            query = query.Where(i => i.Status == filter.Status.Value);

        if (filter.DepartmentId.HasValue)
            query = query.Where(i => i.DepartmentId == filter.DepartmentId.Value);

        if (filter.IncidentDateFrom.HasValue)
            query = query.Where(i => i.IncidentDate >= filter.IncidentDateFrom.Value);

        if (filter.IncidentDateTo.HasValue)
            query = query.Where(i => i.IncidentDate <= filter.IncidentDateTo.Value);

        if (filter.IsRiddorReportable.HasValue)
            query = query.Where(i => i.IsRiddorReportable == filter.IsRiddorReportable.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(i => i.IncidentDate)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(i => new IncidentListResponse(
                i.Id,
                i.ReferenceNumber,
                i.IncidentDate,
                i.Location,
                i.Type,
                i.Severity,
                i.Status,
                i.AffectedPersonName ?? "Employee", // TODO: Join with Users
                i.IsRiddorReportable,
                i.ReportedDate
            ))
            .ToArrayAsync(cancellationToken);

        return new PagedResult<IncidentListResponse>(
            items,
            totalCount,
            filter.Page,
            filter.PageSize,
            (int)Math.Ceiling(totalCount / (double)filter.PageSize)
        );
    }

    public async Task<IncidentResponse> GetIncidentByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var incident = await _context.Incidents
            .Include(i => i.Actions)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        if (incident == null)
            throw new InvalidOperationException($"Incident {id} not found");

        return MapToResponse(incident);
    }

    public async Task<IncidentResponse> CreateIncidentAsync(
        IncidentCreateRequest request,
        Guid reportedById,
        CancellationToken cancellationToken = default)
    {
        var incident = new Incident
        {
            ReferenceNumber = await GenerateReferenceNumberAsync(cancellationToken),
            IncidentDate = request.IncidentDate,
            IncidentTime = request.IncidentTime,
            Location = request.Location,
            DepartmentId = request.DepartmentId,
            Type = request.Type,
            Severity = request.Severity,
            Status = IncidentStatus.Reported,
            AffectedPersonId = request.AffectedPersonId,
            AffectedPersonName = request.AffectedPersonName,
            AffectedPersonType = request.AffectedPersonType,
            ReportedById = reportedById,
            ReportedDate = DateTime.UtcNow,
            WitnessNames = request.WitnessNames,
            Description = request.Description,
            ImmediateAction = request.ImmediateAction,
            InjuryType = request.InjuryType,
            BodyPartAffected = request.BodyPartAffected,
            TreatmentGiven = request.TreatmentGiven,
            RequiredHospitalTreatment = request.RequiredHospitalTreatment,
            DaysAbsence = request.DaysAbsence
        };

        _context.Incidents.Add(incident);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Incident {Id} ({RefNumber}) created by user {UserId}", 
            incident.Id, incident.ReferenceNumber, reportedById);

        // Auto-assess RIDDOR reportability
        await AssessRiddorReportabilityAsync(incident.Id, cancellationToken);

        return await GetIncidentByIdAsync(incident.Id, cancellationToken);
    }

    public async Task<IncidentResponse> UpdateIncidentAsync(
        Guid id,
        IncidentUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        var incident = await _context.Incidents
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        if (incident == null)
            throw new InvalidOperationException($"Incident {id} not found");

        incident.IncidentDate = request.IncidentDate;
        incident.IncidentTime = request.IncidentTime;
        incident.Location = request.Location;
        incident.DepartmentId = request.DepartmentId;
        incident.Type = request.Type;
        incident.Severity = request.Severity;
        incident.Status = request.Status;
        incident.Description = request.Description;
        incident.ImmediateAction = request.ImmediateAction;
        incident.RootCauses = request.RootCauses;
        incident.CorrectiveActions = request.CorrectiveActions;
        incident.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Incident {Id} updated", id);

        return await GetIncidentByIdAsync(id, cancellationToken);
    }

    public async Task DeleteIncidentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var incident = await _context.Incidents
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        if (incident == null)
            throw new InvalidOperationException($"Incident {id} not found");

        incident.IsDeleted = true;
        incident.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Incident {Id} deleted", id);
    }

    public async Task<IncidentResponse> AssessRiddorReportabilityAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var incident = await _context.Incidents
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        if (incident == null)
            throw new InvalidOperationException($"Incident {id} not found");

        // RIDDOR assessment logic
        var isReportable = false;
        RiddorCategory? category = null;

        // Check for death
        if (incident.Severity == IncidentSeverity.Fatal)
        {
            isReportable = true;
            category = RiddorCategory.Death;
        }
        // Check for over-7-day incapacitation
        else if (incident.DaysAbsence > 7)
        {
            isReportable = true;
            category = RiddorCategory.Over7DayIncapacitation;
        }
        // Check for specified injuries
        else if (IsSpecifiedInjury(incident.InjuryType))
        {
            isReportable = true;
            category = RiddorCategory.SpecifiedInjury;
        }
        // Check for dangerous occurrences
        else if (incident.Type == IncidentType.DangerousOccurrence)
        {
            isReportable = true;
            category = RiddorCategory.DangerousOccurrence;
        }
        // Check for occupational disease
        else if (incident.Type == IncidentType.OccupationalDisease)
        {
            isReportable = true;
            category = RiddorCategory.OccupationalDisease;
        }

        incident.IsRiddorReportable = isReportable;
        incident.RiddorCategory = category;

        if (isReportable)
        {
            // Set RIDDOR reporting deadline
            var deadline = category == RiddorCategory.Death || category == RiddorCategory.SpecifiedInjury
                ? incident.IncidentDate.AddDays(10)
                : incident.IncidentDate.AddDays(15);

            incident.RiddorReportDeadline = deadline;

            _logger.LogWarning("Incident {Id} assessed as RIDDOR reportable ({Category}). Deadline: {Deadline}",
                id, category, deadline);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return await GetIncidentByIdAsync(id, cancellationToken);
    }

    public async Task<IncidentResponse> SubmitRiddorReportAsync(
        Guid id,
        string referenceNumber,
        CancellationToken cancellationToken = default)
    {
        var incident = await _context.Incidents
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        if (incident == null)
            throw new InvalidOperationException($"Incident {id} not found");

        if (!incident.IsRiddorReportable)
            throw new InvalidOperationException("Incident is not RIDDOR reportable");

        incident.RiddorReferenceNumber = referenceNumber;
        incident.RiddorReportDate = DateTime.UtcNow;
        incident.Status = IncidentStatus.RiddorReported;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("RIDDOR report submitted for incident {Id}. HSE reference: {RefNumber}",
            id, referenceNumber);

        return await GetIncidentByIdAsync(id, cancellationToken);
    }

    public async Task<byte[]> GenerateRiddorReportPdfAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // TODO: Implement PDF generation for RIDDOR F2508 form
        _logger.LogWarning("RIDDOR PDF generation not yet implemented");
        return Array.Empty<byte>();
    }

    public async Task<IEnumerable<IncidentListResponse>> GetRiddorIncidentsAsync(
        int year,
        CancellationToken cancellationToken = default)
    {
        var startDate = new DateTime(year, 1, 1);
        var endDate = new DateTime(year, 12, 31, 23, 59, 59);

        return await _context.Incidents
            .Where(i => i.IsRiddorReportable &&
                       i.IncidentDate >= startDate &&
                       i.IncidentDate <= endDate)
            .OrderByDescending(i => i.IncidentDate)
            .Select(i => new IncidentListResponse(
                i.Id,
                i.ReferenceNumber,
                i.IncidentDate,
                i.Location,
                i.Type,
                i.Severity,
                i.Status,
                i.AffectedPersonName ?? "Employee",
                i.IsRiddorReportable,
                i.ReportedDate
            ))
            .ToListAsync(cancellationToken);
    }

    private async Task<string> GenerateReferenceNumberAsync(CancellationToken cancellationToken)
    {
        var year = DateTime.UtcNow.Year;
        var count = await _context.Incidents
            .Where(i => i.ReferenceNumber.StartsWith($"INC-{year}-"))
            .CountAsync(cancellationToken);

        return $"INC-{year}-{(count + 1):D5}";
    }

    private static bool IsSpecifiedInjury(string? injuryType)
    {
        if (string.IsNullOrEmpty(injuryType))
            return false;

        var specifiedInjuries = new[]
        {
            "fracture",
            "amputation",
            "loss of sight",
            "crush injury",
            "burn",
            "scalping",
            "unconsciousness",
            "hypothermia"
        };

        return specifiedInjuries.Any(si =>
            injuryType.Contains(si, StringComparison.OrdinalIgnoreCase));
    }

    private static IncidentResponse MapToResponse(Incident incident)
    {
        return new IncidentResponse(
            incident.Id,
            incident.ReferenceNumber,
            incident.IncidentDate,
            incident.IncidentTime,
            incident.Location,
            incident.DepartmentId,
            incident.DepartmentId.HasValue ? "Department Name" : null,
            incident.Type,
            incident.Severity,
            incident.Status,
            incident.AffectedPersonId,
            incident.AffectedPersonName,
            incident.AffectedPersonType,
            incident.ReportedById,
            "Reported By Name", // TODO: Join with Users
            incident.ReportedDate,
            incident.WitnessNames,
            incident.Description,
            incident.ImmediateAction,
            incident.InjuryType,
            incident.BodyPartAffected,
            incident.TreatmentGiven,
            incident.RequiredHospitalTreatment,
            incident.DaysAbsence,
            incident.IsRiddorReportable,
            incident.RiddorCategory,
            incident.RiddorReportDate,
            incident.RiddorReferenceNumber,
            incident.RootCauses,
            incident.CorrectiveActions,
            incident.CreatedAt,
            incident.Actions.Select(a => new IncidentActionResponse(
                a.Id,
                a.ActionDescription,
                a.Priority,
                a.Status,
                a.AssignedToId,
                a.AssignedToId.HasValue ? "Assigned To Name" : null,
                a.DueDate,
                a.CompletedDate
            ))
        );
    }
}
