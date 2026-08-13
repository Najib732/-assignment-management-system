using AssignmentManagment.DTO;
using AssignmentManagment.Interface;

namespace AssignmentManagment.Service;

public class SectionService
{
    private readonly ISection _sectionRepo;

    public SectionService(ISection sectionRepo)
    {
        _sectionRepo = sectionRepo;
    }

    public async Task<List<SectionDTO>> GetAsyncService()
    {
        return await _sectionRepo.GetAsync();
    }

    public async Task<SectionDTO?> GetByIdAsyncService(int id)
    {
        return await _sectionRepo.GetByIdAsync(id);
    }

    public async Task<SectionDTO?> SetSectionNameAsyncService(string name)
    {
        var normalizedName = name.Trim();
        var exists = (await _sectionRepo.GetAsync())
            .Any(x => x.Name == normalizedName);

        if (exists)
            return null;

        return await _sectionRepo.SetSectionNameAsync(normalizedName);
    }

    public async Task<UpdateSectionDTO?> UpdateSectionNameAsyncService(UpdateSectionDTO dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.Name))
            dto.Name = dto.Name.Trim();

        return await _sectionRepo.UpdateSectionNameAsync(dto);
    }

    public async Task<bool> DeleteSectionNameAsyncService(int id)
    {
        return await _sectionRepo.DeleteSectionNameAsync(id);
    }
}
