using AssignmentManagment.DTO;
using AssignmentManagment.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CourseController : ControllerBase
{
    private readonly CourseService _service;

    public CourseController(CourseService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<CourseDTO>>> GetAll() => Ok(await _service.GetAsyncService());

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<CourseDTO>> GetById(int id)
    {
        var value = await _service.GetByIdAsyncService(id);
        return value == null ? NotFound() : Ok(value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CourseDTO>> Create([FromBody] CourseDTO dto)
    {
        var created = await _service.SetCourseAsyncService(dto.Name);
        return created == null ? Conflict("Course already exists.") : Ok(created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateCourseDTO>> Update(int id, [FromBody] UpdateCourseDTO dto)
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
