using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface ISectionWiseSubject
{
    Task<List<SectionWiseSubjectDTO>> GetSubjectsBySectionAsync(int sectionId, int classId, int academicYearId);
}