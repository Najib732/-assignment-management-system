using AssignmentManagment.DTO;
using AssignmentManagment.Interface;

namespace AssignmentManagment.Service;

public class CourseTypeService
{
    private readonly ICourseType _courseTypeRepo;

    public CourseTypeService(ICourseType courseTypeRepo)
    {
        _courseTypeRepo = courseTypeRepo;
    }

    public async Task<List<CourseTypeDTO>> GetAsyncService()
    {
        return await _courseTypeRepo.GetAsync();
    }

    public async Task<CourseTypeDTO?> GetByIdAsyncService(int id)
    {
        return await _courseTypeRepo.GetByIdAsync(id);
    }

    public async Task<CourseTypeDTO?> SetCourseTypeAsyncService(string name)
    {
        var normalizedName = name.Trim();
        var exists = (await _courseTypeRepo.GetAsync())
            .Any(x => x.TypeName == normalizedName);

        if (exists)
            return null;

        return await _courseTypeRepo.SetCourseTypeAsync(normalizedName);
    }

    public async Task<UpdateCourseTypeDTO?> UpdateCourseTypeAsyncService(UpdateCourseTypeDTO dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.TypeName))
            dto.TypeName = dto.TypeName.Trim();

        return await _courseTypeRepo.UpdateCourseTypeAsync(dto);
    }

    public async Task<bool> DeleteCourseTypeAsyncService(int id)
    {
        return await _courseTypeRepo.DeleteCourseTypeAsync(id);
    }
}
