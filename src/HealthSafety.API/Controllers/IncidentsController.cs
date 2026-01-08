using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OneView.Modules.HealthSafety.Core.DTOs;
using OneView.Modules.HealthSafety.Core.Interfaces;
using System.Security.Claims;

namespace OneView.Modules.HealthSafety.API.Controllers;

[ApiController]
[Route("api/healthsafety/incidents")]
[Authorize]
public class IncidentsController : ControllerBase
{
    private readonly IIncidentService _incidentService;
    private readonly ILogger<IncidentsController> _logger;

    public IncidentsController(
        IIncidentService incidentService,
        ILogger<IncidentsController> logger)
    {
        _incidentService = incidentService;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = "RequireHealthSafetyReadPermission")]
    [ProducesResponseType(typeof(PagedResult<IncidentListResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetIncidents([FromQuery] IncidentFilterRequest filter)
    {
        var result = await _incidentService.GetIncidentsAsync(filter);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "RequireHealthSafetyReadPermission")]
    [ProducesResponseType(typeof(IncidentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetIncident(Guid id)
    {
        try
        {
            var result = await _incidentService.GetIncidentByIdAsync(id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Policy = "RequireHealthSafetyCreatePermission")]
    [ProducesResponseType(typeof(IncidentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateIncident([FromBody] IncidentCreateRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var result = await _incidentService.CreateIncidentAsync(request, userId);
            return CreatedAtAction(nameof(GetIncident), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "RequireHealthSafetyUpdatePermission")]
    [ProducesResponseType(typeof(IncidentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateIncident(Guid id, [FromBody] IncidentUpdateRequest request)
    {
        try
        {
            var result = await _incidentService.UpdateIncidentAsync(id, request);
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
    public async Task<IActionResult> DeleteIncident(Guid id)
    {
        try
        {
            await _incidentService.DeleteIncidentAsync(id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/assess-riddor")]
    [Authorize(Policy = "RequireHealthSafetyRiddorPermission")]
    [ProducesResponseType(typeof(IncidentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssessRiddorReportability(Guid id)
    {
        try
        {
            var result = await _incidentService.AssessRiddorReportabilityAsync(id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/submit-riddor")]
    [Authorize(Policy = "RequireHealthSafetyRiddorPermission")]
    [ProducesResponseType(typeof(IncidentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SubmitRiddorReport(Guid id, [FromBody] RiddorSubmitRequest request)
    {
        try
        {
            var result = await _incidentService.SubmitRiddorReportAsync(id, request.ReferenceNumber);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}/riddor-report-pdf")]
    [Authorize(Policy = "RequireHealthSafetyRiddorPermission")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GenerateRiddorReportPdf(Guid id)
    {
        try
        {
            var pdfBytes = await _incidentService.GenerateRiddorReportPdfAsync(id);
            return File(pdfBytes, "application/pdf", $"RIDDOR-Report-{id}.pdf");
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("riddor")]
    [Authorize(Policy = "RequireHealthSafetyRiddorPermission")]
    [ProducesResponseType(typeof(IEnumerable<IncidentListResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRiddorIncidents([FromQuery] int year)
    {
        if (year == 0) year = DateTime.UtcNow.Year;
        var result = await _incidentService.GetRiddorIncidentsAsync(year);
        return Ok(result);
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
    }
}

public record RiddorSubmitRequest(string ReferenceNumber);
