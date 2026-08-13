using AssignmentManagment.DTO;
using AssignmentManagment.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TeacherAcademicProfileController : ControllerBase
{
    private readonly TeacherAcademicProfileService _profileService;

    public TeacherAcademicProfileController(TeacherAcademicProfileService profileService)
    {
        _profileService = profileService;
    }

    // GET: api/TeacherAcademicProfile
    [HttpGet]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<ActionResult<List<TeacherAcademicProfileDTO>>> Get()
    {
        var result = await _profileService.GetAsyncService();
        return Ok(result);
    }

    // GET: api/TeacherAcademicProfile/by-user-year?userId=1&academicYearId=2
    [HttpGet("by-user-year")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<ActionResult<TeacherAcademicProfileDTO>> GetByUserAndYear(
        [FromQuery] int userId, [FromQuery] int academicYearId)
    {
        var result = await _profileService.GetByUserAndYearAsyncService(userId, academicYearId);
        if (result is null)
        {
            return NotFound($"No profile found for UserId {userId} in AcademicYearId {academicYearId}.");
        }

        return Ok(result);
    }

    // POST: api/TeacherAcademicProfile
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<TeacherAcademicProfileDTO>> Create([FromBody] TeacherAcademicProfileDTO dto)
    {
        var result = await _profileService.CreateAsyncService(dto);
        return CreatedAtAction(nameof(GetByUserAndYear),
            new { userId = result?.UserId, academicYearId = result?.AcademicYearId }, result);
    }

    // PUT: api/TeacherAcademicProfile
    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateTeacherAcademicProfileDTO>> Update([FromBody] UpdateTeacherAcademicProfileDTO dto)
    {
        var result = await _profileService.UpdateAsyncService(dto);
        return Ok(result);
    }

    // DELETE: api/TeacherAcademicProfile/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<bool>> Delete(int id)
    {
        var result = await _profileService.DeleteAsyncService(id);
        if (!result)
        {
            return NotFound($"TeacherAcademicProfile with Id {id} not found.");
        }

        return Ok(result);
    }
}