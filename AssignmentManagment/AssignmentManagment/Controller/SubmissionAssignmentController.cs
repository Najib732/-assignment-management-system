using System.Security.Claims;
using AssignmentManagment.DTO;
using AssignmentManagment.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]

public class SubmissionAssignmentController : ControllerBase
{
    private readonly SubmissionAssignmentService _service;

    public SubmissionAssignmentController(SubmissionAssignmentService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<SubmissionAssignmentResponseDTO>>> GetAll()
    {
        var result = await _service.GetAllSubmissions();
        return Ok(result);
    }

    [HttpGet("mine")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<SubmissionAssignmentResponseDTO>>> GetMine()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("nameid")?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized("Could not identify the current user.");

        var result = await _service.GetSubmissionsForStudent(userId);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<SubmissionAssignmentResponseDTO>> GetById(int id)
    {
        try
        {
            var result = await _service.GetSubmissionById(id);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<SubmissionAssignmentResponseDTO>> Create([FromForm] SubmissionAssignmentDTO dto)
    {
        try
        {
            var result = await _service.CreateSubmission(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<SubmissionAssignmentResponseDTO>> Update([FromForm] UpdateSubmissionAssignmentDTO dto)
    {
        try
        {
            var result = await _service.UpdateSubmission(dto);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteSubmission(id);

        if (!deleted)
        {
            return NotFound($"SubmissionAssignment with Id {id} not found.");
        }

        return NoContent();
    }
}