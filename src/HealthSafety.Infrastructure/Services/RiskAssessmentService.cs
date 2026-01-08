using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OneView.Modules.HealthSafety.Core.DTOs;
using OneView.Modules.HealthSafety.Core.Entities;
using OneView.Modules.HealthSafety.Core.Enums;
using OneView.Modules.HealthSafety.Core.Interfaces;
using OneView.Modules.HealthSafety.Infrastructure.Data;

namespace OneView.Modules.HealthSafety.Infrastructure.Services;

/// <summary>
/// Risk assessment service implementation
/// </summary>
public class RiskAssessmentService : IRiskAssessmentService
{
    private readonly HealthSafetyDbContext _context;
    private readonly ILogger<RiskAssessmentService> _logger;

    public RiskAssessmentService(
        HealthSafetyDbContext context,
        ILogger<RiskAssessmentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<RiskAssessmentListResponse>> GetRiskAssessmentsAsync(
        RiskAssessmentFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        var query = _context.RiskAssessments
            .Include(r => r.Hazards)
            .AsQueryable();

        // Apply filters
        if (filter.Status.HasValue)
            query = query.Where(r => r.Status == filter.Status.Value);

        if (filter.Type.HasValue)
            query = query.Where(r => r.Type == filter.Type.Value);

        if (filter.DepartmentId.HasValue)
            query = query.Where(r => r.DepartmentId == filter.DepartmentId.Value);

        if (filter.AssessorId.HasValue)
            query = query.Where(r => r.AssessorId == filter.AssessorId.Value);

        if (filter.AssessmentDateFrom.HasValue)
            query = query.Where(r => r.AssessmentDate >= filter.AssessmentDateFrom.Value);

        if (filter.AssessmentDateTo.HasValue)
            query = query.Where(r => r.AssessmentDate <= filter.AssessmentDateTo.Value);

        if (filter.ReviewDueBefore.HasValue)
            query = query.Where(r => r.NextReviewDate.HasValue && r.NextReviewDate <= filter.ReviewDueBefore.Value);

        if (filter.Variant.HasValue)
            query = query.Where(r => r.ApplicableVariant == filter.Variant.Value || r.ApplicableVariant == null);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(r => new RiskAssessmentListResponse(
                r.Id,
                r.Title,
                r.Type,
                r.Status,
                "User Name", // TODO: Join with Users table
                r.AssessmentDate,
                r.NextReviewDate,
                r.Hazards.Count,
                r.Hazards.Count(h => h.RiskRating >= 15) // High risk = 15+
            ))
            .ToArrayAsync(cancellationToken);

        return new PagedResult<RiskAssessmentListResponse>(
            items,
            totalCount,
            filter.Page,
            filter.PageSize,
            (int)Math.Ceiling(totalCount / (double)filter.PageSize)
        );
    }

    public async Task<RiskAssessmentResponse> GetRiskAssessmentByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var assessment = await _context.RiskAssessments
            .Include(r => r.Hazards)
            .Include(r => r.Controls)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (assessment == null)
            throw new InvalidOperationException($"Risk assessment {id} not found");

        return MapToResponse(assessment);
    }

    public async Task<RiskAssessmentResponse> CreateRiskAssessmentAsync(
        RiskAssessmentCreateRequest request,
        Guid assessorId,
        CancellationToken cancellationToken = default)
    {
        var assessment = new RiskAssessment
        {
            Title = request.Title,
            Description = request.Description,
            Type = request.Type,
            Status = RiskAssessmentStatus.Draft,
            AssessorId = assessorId,
            DepartmentId = request.DepartmentId,
            Location = request.Location,
            AssessmentDate = request.AssessmentDate,
            NextReviewDate = request.NextReviewDate ?? request.AssessmentDate.AddYears(1),
            Notes = request.Notes,
            ReferenceNumber = await GenerateReferenceNumberAsync(cancellationToken)
        };

        // Add hazards
        foreach (var hazardRequest in request.Hazards)
        {
            assessment.Hazards.Add(new RiskAssessmentHazard
            {
                HazardDescription = hazardRequest.HazardDescription,
                WhoAtRisk = hazardRequest.WhoAtRisk,
                Likelihood = hazardRequest.Likelihood,
                Severity = hazardRequest.Severity,
                ExistingControls = hazardRequest.ExistingControls,
                ResidualLikelihood = hazardRequest.ResidualLikelihood,
                ResidualSeverity = hazardRequest.ResidualSeverity
            });
        }

        // Add controls
        foreach (var controlRequest in request.Controls)
        {
            assessment.Controls.Add(new RiskAssessmentControl
            {
                ControlMeasure = controlRequest.ControlMeasure,
                Type = controlRequest.Type,
                Status = ControlStatus.Planned,
                OwnerId = controlRequest.OwnerId,
                DueDate = controlRequest.DueDate,
                Notes = controlRequest.Notes
            });
        }

        _context.RiskAssessments.Add(assessment);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Risk assessment {Id} created by user {AssessorId}", assessment.Id, assessorId);

        return await GetRiskAssessmentByIdAsync(assessment.Id, cancellationToken);
    }

    public async Task<RiskAssessmentResponse> UpdateRiskAssessmentAsync(
        Guid id,
        RiskAssessmentUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        var assessment = await _context.RiskAssessments
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (assessment == null)
            throw new InvalidOperationException($"Risk assessment {id} not found");

        assessment.Title = request.Title;
        assessment.Description = request.Description;
        assessment.Type = request.Type;
        assessment.DepartmentId = request.DepartmentId;
        assessment.Location = request.Location;
        assessment.AssessmentDate = request.AssessmentDate;
        assessment.NextReviewDate = request.NextReviewDate;
        assessment.Notes = request.Notes;
        assessment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Risk assessment {Id} updated", id);

        return await GetRiskAssessmentByIdAsync(id, cancellationToken);
    }

    public async Task DeleteRiskAssessmentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var assessment = await _context.RiskAssessments
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (assessment == null)
            throw new InvalidOperationException($"Risk assessment {id} not found");

        assessment.IsDeleted = true;
        assessment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Risk assessment {Id} deleted", id);
    }

    public async Task<RiskAssessmentResponse> ApproveRiskAssessmentAsync(
        Guid id,
        Guid reviewerId,
        CancellationToken cancellationToken = default)
    {
        var assessment = await _context.RiskAssessments
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (assessment == null)
            throw new InvalidOperationException($"Risk assessment {id} not found");

        assessment.Status = RiskAssessmentStatus.Approved;
        assessment.ReviewerId = reviewerId;
        assessment.ReviewDate = DateTime.UtcNow;
        assessment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Risk assessment {Id} approved by user {ReviewerId}", id, reviewerId);

        return await GetRiskAssessmentByIdAsync(id, cancellationToken);
    }

    public async Task<RiskAssessmentResponse> CreateNewVersionAsync(
        Guid id,
        Guid assessorId,
        CancellationToken cancellationToken = default)
    {
        var currentVersion = await _context.RiskAssessments
            .Include(r => r.Hazards)
            .Include(r => r.Controls)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (currentVersion == null)
            throw new InvalidOperationException($"Risk assessment {id} not found");

        // Archive current version
        currentVersion.Status = RiskAssessmentStatus.Archived;

        // Create new version
        var newVersion = new RiskAssessment
        {
            Title = currentVersion.Title,
            Description = currentVersion.Description,
            Type = currentVersion.Type,
            Status = RiskAssessmentStatus.Draft,
            AssessorId = assessorId,
            DepartmentId = currentVersion.DepartmentId,
            Location = currentVersion.Location,
            AssessmentDate = DateTime.UtcNow,
            NextReviewDate = DateTime.UtcNow.AddYears(1),
            Version = currentVersion.Version + 1,
            PreviousVersionId = currentVersion.Id,
            ApplicableVariant = currentVersion.ApplicableVariant,
            ReferenceNumber = currentVersion.ReferenceNumber
        };

        // Copy hazards
        foreach (var hazard in currentVersion.Hazards)
        {
            newVersion.Hazards.Add(new RiskAssessmentHazard
            {
                HazardDescription = hazard.HazardDescription,
                WhoAtRisk = hazard.WhoAtRisk,
                Likelihood = hazard.Likelihood,
                Severity = hazard.Severity,
                ExistingControls = hazard.ExistingControls
            });
        }

        // Copy controls
        foreach (var control in currentVersion.Controls)
        {
            newVersion.Controls.Add(new RiskAssessmentControl
            {
                ControlMeasure = control.ControlMeasure,
                Type = control.Type,
                Status = control.Status,
                OwnerId = control.OwnerId
            });
        }

        _context.RiskAssessments.Add(newVersion);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("New version of risk assessment {Id} created (version {Version})", newVersion.Id, newVersion.Version);

        return await GetRiskAssessmentByIdAsync(newVersion.Id, cancellationToken);
    }

    public async Task<IEnumerable<RiskAssessmentListResponse>> GetReviewsDueAsync(
        DateTime beforeDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.RiskAssessments
            .Where(r => r.Status == RiskAssessmentStatus.Approved &&
                       r.NextReviewDate.HasValue &&
                       r.NextReviewDate.Value <= beforeDate)
            .Select(r => new RiskAssessmentListResponse(
                r.Id,
                r.Title,
                r.Type,
                r.Status,
                "User Name", // TODO: Join with Users
                r.AssessmentDate,
                r.NextReviewDate,
                r.Hazards.Count,
                r.Hazards.Count(h => h.RiskRating >= 15)
            ))
            .ToListAsync(cancellationToken);
    }

    private async Task<string> GenerateReferenceNumberAsync(CancellationToken cancellationToken)
    {
        var year = DateTime.UtcNow.Year;
        var count = await _context.RiskAssessments
            .Where(r => r.ReferenceNumber!.StartsWith($"RA-{year}-"))
            .CountAsync(cancellationToken);

        return $"RA-{year}-{(count + 1):D4}";
    }

    private static RiskAssessmentResponse MapToResponse(RiskAssessment assessment)
    {
        return new RiskAssessmentResponse(
            assessment.Id,
            assessment.Title,
            assessment.Description,
            assessment.Type,
            assessment.Status,
            assessment.AssessorId,
            "Assessor Name", // TODO: Join with Users
            assessment.ReviewerId,
            assessment.ReviewerId.HasValue ? "Reviewer Name" : null,
            assessment.DepartmentId,
            assessment.DepartmentId.HasValue ? "Department Name" : null,
            assessment.Location,
            assessment.AssessmentDate,
            assessment.ReviewDate,
            assessment.NextReviewDate,
            assessment.Version,
            assessment.ReferenceNumber,
            assessment.Notes,
            assessment.ApplicableVariant,
            assessment.CreatedAt,
            assessment.UpdatedAt,
            assessment.Hazards.Select(h => new RiskAssessmentHazardResponse(
                h.Id,
                h.HazardDescription,
                h.WhoAtRisk,
                h.Likelihood,
                h.Severity,
                h.RiskRating,
                h.ExistingControls,
                h.ResidualLikelihood,
                h.ResidualSeverity,
                h.ResidualRiskRating
            )),
            assessment.Controls.Select(c => new RiskAssessmentControlResponse(
                c.Id,
                c.ControlMeasure,
                c.Type,
                c.Status,
                c.OwnerId,
                c.OwnerId.HasValue ? "Owner Name" : null,
                c.ImplementationDate,
                c.DueDate,
                c.CompletionDate,
                c.Notes
            ))
        );
    }
}
