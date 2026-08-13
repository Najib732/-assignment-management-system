using AssignmentManagment.DTO;
using AssignmentManagment.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AssignmentStatusController : ControllerBase
{
    private readonly AssignmentStatusService _service;

    public AssignmentStatusController(AssignmentStatusService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<AssignmentStatusDTO>>> GetAll()
    {
        var result = await _service.GetAllAssignmentStatuses();
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<AssignmentStatusDTO>> GetById(int id)
    {
        try
        {
            var result = await _service.GetAssignmentStatusById(id);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AssignmentStatusDTO>> Create([FromBody] AssignmentStatusDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _service.CreateAssignmentStatus(dto);
        return Ok(result);
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateAssignmentStatusDTO>> Update([FromBody] UpdateAssignmentStatusDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var result = await _service.UpdateAssignmentStatus(dto);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAssignmentStatus(id);

        if (!deleted)
        {
            return NotFound($"AssignmentStatus with Id {id} not found.");
        }

        return NoContent();
    }
}