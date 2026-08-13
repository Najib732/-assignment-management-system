using AssignmentManagment.Data;
using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface ICourse
{
    Task<List<CourseDTO>> GetAsync();
    Task<CourseDTO?> GetByIdAsync(int id);
    Task<CourseDTO?> SetCourseAsync(string name);
    Task<UpdateCourseDTO?> UpdateCourseAsync(UpdateCourseDTO dto);
    Task<bool> DeleteCourseAsync(int id);
}
