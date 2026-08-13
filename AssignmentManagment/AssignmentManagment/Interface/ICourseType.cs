using AssignmentManagment.Data;
using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface ICourseType
{
    Task<List<CourseTypeDTO>> GetAsync();
    Task<CourseTypeDTO?> GetByIdAsync(int id); 
    Task<CourseTypeDTO?> SetCourseTypeAsync(string name);
    Task<UpdateCourseTypeDTO?> UpdateCourseTypeAsync(UpdateCourseTypeDTO dto);
    Task<bool> DeleteCourseTypeAsync(int id);
}
