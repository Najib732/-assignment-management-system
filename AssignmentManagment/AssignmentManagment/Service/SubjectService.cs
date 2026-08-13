using AssignmentManagment.DTO;
using AssignmentManagment.Interface;

namespace AssignmentManagment.Service;

public class SubjectService
{
    private readonly ISubject _subjectRepo;

    public SubjectService(ISubject subjectRepo)
    {
        _subjectRepo = subjectRepo;
    }

    public async Task<List<SubjectDTO>> GetAsyncService()
    {
        return await _subjectRepo.GetAsync();
    }

    public async Task<SubjectDTO?> GetByIdAsyncService(int id)
    {
        return await _subjectRepo.GetByIdAsync(id);
    }

    public async Task<SubjectDTO?> SetSubjectAsyncService(string name)
    {
        var normalizedName = name.Trim();
        var exists = (await _subjectRepo.GetAsync())
            .Any(x => x.Name == normalizedName);

        if (exists)
            return null;

        return await _subjectRepo.SetSubjectAsync(normalizedName);
    }

    public async Task<UpdateSubjectDTO?> UpdateCourseAsyncService(UpdateSubjectDTO dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.Name))
            dto.Name = dto.Name.Trim();

        return await _subjectRepo.UpdateCourseAsync(dto);
    }

    public async Task<bool> DeleteCourseAsyncService(int id)
    {
        return await _subjectRepo.DeleteCourseAsync(id);
    }
}
