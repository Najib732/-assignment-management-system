using AssignmentManagment.Data;
using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface ISubject
{
    Task<List<SubjectDTO>> GetAsync();
    Task<SubjectDTO?> GetByIdAsync(int id);
    Task<SubjectDTO?> SetSubjectAsync(string name);
    Task<UpdateSubjectDTO?> UpdateCourseAsync(UpdateSubjectDTO dto);
    Task<bool> DeleteCourseAsync(int id);
}
