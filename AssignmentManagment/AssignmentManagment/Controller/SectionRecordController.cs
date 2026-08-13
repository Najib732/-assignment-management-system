using AssignmentManagment.DTO;
using AssignmentManagment.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SectionRecordController : ControllerBase
{
    private readonly SectionRecordService _service;

    public SectionRecordController(SectionRecordService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<SectionRecordDTO>>> GetAll() => Ok(await _service.GetAsyncService());

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<SectionRecordDTO>> GetById(int id)
    {
        var value = await _service.GetByIdAsyncService(id);
        return value == null ? NotFound() : Ok(value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SectionRecordDTO>> Create([FromBody] SectionRecordDTO dto)
    {
        var created = await _service.SetSectionRecordAsyncService(dto);
        return created == null ? Conflict("This section/class/academic year combination already exists.") : Ok(created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateSectionRecordDTO>> Update(int id, [FromBody] UpdateSectionRecordDTO dto)
    {
        dto.Id = id;
        var updated = await _service.UpdateSectionRecordAsyncService(dto);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteSectionRecordAsyncService(id);
        return deleted ? NoContent() : NotFound();
    }
}
