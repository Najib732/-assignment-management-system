using AssignmentManagment.DTO;
using AssignmentManagment.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CourseTypeController : ControllerBase
{
    private readonly CourseTypeService _service;

    public CourseTypeController(CourseTypeService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<CourseTypeDTO>>> GetAll() => Ok(await _service.GetAsyncService());

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<CourseTypeDTO>> GetById(int id)
    {
        var value = await _service.GetByIdAsyncService(id);
        return value == null ? NotFound() : Ok(value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CourseTypeDTO>> Create([FromBody] CourseTypeDTO dto)
    {
        var created = await _service.SetCourseTypeAsyncService(dto.TypeName);
        return created == null ? Conflict("Course type already exists.") : Ok(created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateCourseTypeDTO>> Update(int id, [FromBody] UpdateCourseTypeDTO dto)
    {
        dto.Id = id;
        var updated = await _service.UpdateCourseTypeAsyncService(dto);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteCourseTypeAsyncService(id);
        return deleted ? NoContent() : NotFound();
    }
}
