using AssignmentManagment.DTO;
using AssignmentManagment.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AssignmentController : ControllerBase
{
    private readonly AssignmentService _service;

    public AssignmentController(AssignmentService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<AssignmentResponseDTO>>> GetAll()
    {
        var result = await _service.GetAllAssignments();
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<AssignmentResponseDTO>> GetById(int id)
    {
        try
        {
            var result = await _service.GetAssignmentById(id);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<ActionResult<AssignmentResponseDTO>> Create([FromForm] AssignmentDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _service.CreateAssignment(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<ActionResult<AssignmentResponseDTO>> Update([FromForm] UpdateAssignmentDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var result = await _service.UpdateAssignment(dto);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAssignment(id);

        if (!deleted)
        {
            return NotFound($"Assignment with Id {id} not found.");
        }

        return NoContent();
    }
}