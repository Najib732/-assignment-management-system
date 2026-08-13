using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class SectionWiseSubject:DbRepo,ISectionWiseSubject
{
    public SectionWiseSubject(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<SectionWiseSubjectDTO>> GetSubjectsBySectionAsync(int sectionId, int classId, int academicYearId)
    {
        var subjects = await _context.SubjectRecords
            .Where(s => s.ClassId == classId && s.AcademicYearId == academicYearId)
            .ToListAsync();

        return subjects.Select(s => new SectionWiseSubjectDTO
        {
            SubjectRecordId = s.Id,
            SectionId = sectionId,
            ClassId = s.ClassId,
            CourseId = s.CourseId,
            SubjectId = s.SubjectId,
            AcademicYearId = s.AcademicYearId,
            TypeId = s.TypeId
        }).ToList();
    }
    
    
    
    
    
}