using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OneView.Modules.HealthSafety.Core.DTOs;
using OneView.Modules.HealthSafety.Core.Interfaces;
using System.Security.Claims;

namespace OneView.Modules.HealthSafety.API.Controllers;

[ApiController]
[Route("api/healthsafety/risk-assessments")]
[Authorize]
public class RiskAssessmentsController : ControllerBase
{
    private readonly IRiskAssessmentService _riskAssessmentService;
    private readonly ILogger<RiskAssessmentsController> _logger;

    public RiskAssessmentsController(
        IRiskAssessmentService riskAssessmentService,
        ILogger<RiskAssessmentsController> logger)
    {
        _riskAssessmentService = riskAssessmentService;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = "RequireHealthSafetyReadPermission")]
    [ProducesResponseType(typeof(PagedResult<RiskAssessmentListResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRiskAssessments([FromQuery] RiskAssessmentFilterRequest filter)
    {
        var result = await _riskAssessmentService.GetRiskAssessmentsAsync(filter);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "RequireHealthSafetyReadPermission")]
    [ProducesResponseType(typeof(RiskAssessmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRiskAssessment(Guid id)
    {
        try
        {
            var result = await _riskAssessmentService.GetRiskAssessmentByIdAsync(id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Policy = "RequireHealthSafetyCreatePermission")]
    [ProducesResponseType(typeof(RiskAssessmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateRiskAssessment([FromBody] RiskAssessmentCreateRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var result = await _riskAssessmentService.CreateRiskAssessmentAsync(request, userId);
            return CreatedAtAction(nameof(GetRiskAssessment), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "RequireHealthSafetyUpdatePermission")]
    [ProducesResponseType(typeof(RiskAssessmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateRiskAssessment(Guid id, [FromBody] RiskAssessmentUpdateRequest request)
    {
        try
        {
            var result = await _riskAssessmentService.UpdateRiskAssessmentAsync(id, request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "RequireHealthSafetyDeletePermission")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteRiskAssessment(Guid id)
    {
        try
        {
            await _riskAssessmentService.DeleteRiskAssessmentAsync(id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/approve")]
    [Authorize(Policy = "RequireHealthSafetyApprovePermission")]
    [ProducesResponseType(typeof(RiskAssessmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ApproveRiskAssessment(Guid id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var result = await _riskAssessmentService.ApproveRiskAssessmentAsync(id, userId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/create-version")]
    [Authorize(Policy = "RequireHealthSafetyCreatePermission")]
    [ProducesResponseType(typeof(RiskAssessmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateNewVersion(Guid id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var result = await _riskAssessmentService.CreateNewVersionAsync(id, userId);
            return CreatedAtAction(nameof(GetRiskAssessment), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("reviews-due")]
    [Authorize(Policy = "RequireHealthSafetyReadPermission")]
    [ProducesResponseType(typeof(IEnumerable<RiskAssessmentListResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReviewsDue([FromQuery] DateTime? beforeDate)
    {
        var date = beforeDate ?? DateTime.UtcNow.AddMonths(1);
        var result = await _riskAssessmentService.GetReviewsDueAsync(date);
        return Ok(result);
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
    }
}
