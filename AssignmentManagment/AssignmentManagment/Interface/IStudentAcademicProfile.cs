using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface IStudentAcademicProfile
{
    Task<List<StudentAcademicProfileDTO>> GetAsync();
    Task<StudentAcademicProfileDTO?> GetByUserAndYearAsync(int userId, int academicYearId);
    Task<StudentAcademicProfileDTO?> CreateAsync(StudentAcademicProfileDTO dto);
    Task<UpdateStudentAcademicProfileDTO?> UpdateAsync(UpdateStudentAcademicProfileDTO dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> CheckDuplicateAsync(int studentId, int classId, int sectionId, int academicYearId, int? excludeId = null);
}