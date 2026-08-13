using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface ITeacherAcademicProfile
{
    Task<List<TeacherAcademicProfileDTO>> GetAsync();
    Task<TeacherAcademicProfileDTO?> GetByUserAndYearAsync(int userId, int academicYearId);
    Task<TeacherAcademicProfileDTO?> CreateAsync(TeacherAcademicProfileDTO dto);
    Task<UpdateTeacherAcademicProfileDTO?> UpdateAsync(UpdateTeacherAcademicProfileDTO dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> CheckDuplicateAsync(int userId, int classId, int sectionId, int academicYearId, int? excludeId = null);
}