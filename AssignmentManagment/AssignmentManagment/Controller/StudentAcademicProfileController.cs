using AssignmentManagment.DTO;
using AssignmentManagment.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentAcademicProfileController : ControllerBase
{
    private readonly StudentAcademicProfileService _profileService;

    public StudentAcademicProfileController(StudentAcademicProfileService profileService)
    {
        _profileService = profileService;
    }

    // GET: api/StudentAcademicProfile
    [HttpGet]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<StudentAcademicProfileDTO>>> Get()
    {
        var result = await _profileService.GetAsyncService();
        return Ok(result);
    }

    // GET: api/StudentAcademicProfile/by-user-year?userId=1&academicYearId=2
    [HttpGet("by-user-year")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<StudentAcademicProfileDTO>> GetByUserAndYear(
        [FromQuery] int userId, [FromQuery] int academicYearId)
    {
        var result = await _profileService.GetByUserAndYearAsyncService(userId, academicYearId);
        if (result is null)
        {
            return NotFound($"No profile found for UserId {userId} in AcademicYearId {academicYearId}.");
        }

        return Ok(result);
    }

    // POST: api/StudentAcademicProfile
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<StudentAcademicProfileDTO>> Create([FromBody] StudentAcademicProfileDTO dto)
    {
        var result = await _profileService.CreateAsyncService(dto);
        return CreatedAtAction(nameof(GetByUserAndYear),
            new { userId = result?.UserId, academicYearId = result?.AcademicYearId }, result);
    }

    // PUT: api/StudentAcademicProfile
    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateStudentAcademicProfileDTO>> Update([FromBody] UpdateStudentAcademicProfileDTO dto)
    {
        var result = await _profileService.UpdateAsyncService(dto);
        return Ok(result);
    }

    // DELETE: api/StudentAcademicProfile/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<bool>> Delete(int id)
    {
        var result = await _profileService.DeleteAsyncService(id);
        if (!result)
        {
            return NotFound($"StudentAcademicProfile with Id {id} not found.");
        }

        return Ok(result);
    }
}