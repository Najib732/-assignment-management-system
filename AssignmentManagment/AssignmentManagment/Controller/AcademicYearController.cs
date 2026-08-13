using AssignmentManagment.DTO;
using AssignmentManagment.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AcademicYearController : ControllerBase
{
    private readonly AcademicYearService _service;

    public AcademicYearController(AcademicYearService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<AcademicYearDTO>>> GetAll()
    {
        return Ok(await _service.GetAsyncService());
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<AcademicYearDTO>> GetById(int id)
    {
        var academicYear = await _service.GetByIdAsyncService(id);
        return academicYear == null ? NotFound() : Ok(academicYear);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AcademicYearDTO>> Create([FromBody] AcademicYearDTO dto)
    {
        var created = await _service.SetAcademicYearAsyncService(dto.Year);
        return created == null ? Conflict("Academic year already exists.") : Ok(created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateAcademicYearDTO>> Update(int id, [FromBody] UpdateAcademicYearDTO dto)
    {
        dto.Id = id;
        var updated = await _service.UpdateAcademicYearAsyncService(dto);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAcademicYearAsyncService(id);
        return deleted ? NoContent() : NotFound();
    }
}
