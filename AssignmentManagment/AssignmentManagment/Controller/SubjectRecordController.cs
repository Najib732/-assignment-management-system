using AssignmentManagment.DTO;
using AssignmentManagment.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssignmentManagment.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubjectRecordController : ControllerBase
{
    private readonly SubjectRecordService _subjectService;

    public SubjectRecordController(SubjectRecordService subjectService)
    {
        _subjectService = subjectService;
    }

    [HttpGet]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<List<SubjectRecordDTO>>> Get()
    {
        var result = await _subjectService.GetAsyncService();
        return Ok(result);
    }


    [HttpGet("{id}")]
    [Authorize(Roles = "Student,Teacher,Admin")]
    public async Task<ActionResult<SubjectRecordDTO>> GetById(int id)
    {
        var result = await _subjectService.GetByIdAsyncService(id);
        if (result is null)
        {
            return NotFound($"SubjectRecord with Id {id} not found.");
        }

        return Ok(result);
    }


    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SubjectRecordDTO>> Create([FromBody] SubjectRecordDTO dto)
    {
        var result = await _subjectService.SetAcademicYearAsyncService(dto);
        return CreatedAtAction(nameof(GetById), new { id = result?.Id }, result);
    }


    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateAcademicYearDTO>> Update([FromBody] UpdateSubjectRecordDTO dto)
    {
        var result = await _subjectService.UpdateAcademicYearAsyncSerivce(dto);
        return Ok(result);
    }


    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<bool>> Delete(int id)
    {
        var result = await _subjectService.DeleteAcademicYearAsyncService(id);
        if (!result)
        {
            return NotFound($"SubjectRecord with Id {id} not found.");
        }

        return Ok(result);
    }
}