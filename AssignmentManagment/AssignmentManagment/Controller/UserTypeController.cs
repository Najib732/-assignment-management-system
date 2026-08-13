using AssignmentManagment.DTO;
using AssignmentManagment.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controller;

[ApiController]
[Route("api/[controller]")] [Authorize(Roles = "Admin")]
public class UserTypeController : ControllerBase
{
    private readonly UserTypeService _service;

    public UserTypeController(UserTypeService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<UserTypeDTO>>> GetAll() => Ok(await _service.GetAsyncService());

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<UserTypeDTO>> GetById(int id)
    {
        var value = await _service.GetByIdAsyncService(id);
        return value == null ? NotFound() : Ok(value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserTypeDTO>> Create([FromBody] UserTypeDTO dto)
    {
        var created = await _service.SetUserTypeAsyncService(dto.TypeName);
        return created == null ? Conflict("User type already exists.") : Ok(created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateUserTypeDTO>> Update(int id, [FromBody] UpdateUserTypeDTO dto)
    {
        dto.Id = id;
        var updated = await _service.UpdateUserTypeAsyncService(dto);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteUserTypeAsyncService(id);
        return deleted ? NoContent() : NotFound();
    }
}
