using AssignmentManagment.DTO;
using AssignmentManagment.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubjectController : ControllerBase
{
    private readonly SubjectService _service;

    public SubjectController(SubjectService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<SubjectDTO>>> GetAll() => Ok(await _service.GetAsyncService());

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<SubjectDTO>> GetById(int id)
    {
        var value = await _service.GetByIdAsyncService(id);
        return value == null ? NotFound() : Ok(value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SubjectDTO>> Create([FromBody] SubjectDTO dto)
    {
        var created = await _service.SetSubjectAsyncService(dto.Name);
        return created == null ? Conflict("Subject already exists.") : Ok(created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateSubjectDTO>> Update(int id, [FromBody] UpdateSubjectDTO dto)
    {
        dto.Id = id;
        var updated = await _service.UpdateCourseAsyncService(dto);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteCourseAsyncService(id);
        return deleted ? NoContent() : NotFound();
    }
}
