using AssignmentManagment.DTO;
using AssignmentManagment.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClassController : ControllerBase
{
    private readonly ClassService _service;

    public ClassController(ClassService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<ClassDTO>>> GetAll() => Ok(await _service.GetAsyncService());

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<ClassDTO>> GetById(int id)
    {
        var value = await _service.GetByIdAsyncService(id);
        return value == null ? NotFound() : Ok(value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ClassDTO>> Create([FromBody] ClassDTO dto)
    {
        var created = await _service.SetClassAsyncService(dto.Name);
        return created == null ? Conflict("Class already exists.") : Ok(created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateClassDto>> Update(int id, [FromBody] UpdateClassDto dto)
    {
        dto.Id = id;
        var updated = await _service.UpdateClassAsyncService(dto);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteClassAsyncService(id);
        return deleted ? NoContent() : NotFound();
    }
}
