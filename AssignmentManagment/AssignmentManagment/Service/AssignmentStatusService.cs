using AssignmentManagment.DTO;
using AssignmentManagment.Repo;

namespace AssignmentManagment.Services;

public class AssignmentStatusService
{
    private readonly IAssignmentStatusRepo _repo;

    public AssignmentStatusService(IAssignmentStatusRepo repo)
    {
        _repo = repo;
    }

    public async Task<List<AssignmentStatusDTO>> GetAllAssignmentStatuses()
    {
        return await _repo.GetAsyncRepo();
    }

    public async Task<AssignmentStatusDTO> GetAssignmentStatusById(int id)
    {
        var result = await _repo.GetAsyncIdRepo(id);

        if (result == null)
        {
            throw new KeyNotFoundException($"AssignmentStatus with Id {id} not found.");
        }

        return result;
    }

    public async Task<AssignmentStatusDTO> CreateAssignmentStatus(AssignmentStatusDTO dto)
    {
        return await _repo.SetAssignmentStatusAsyncRepo(dto);
    }

    public async Task<UpdateAssignmentStatusDTO> UpdateAssignmentStatus(UpdateAssignmentStatusDTO dto)
    {
        return await _repo.UpdateAssignmentStatusAsyncRepo(dto);
    }

    public async Task<bool> DeleteAssignmentStatus(int id)
    {
        return await _repo.DeleteAssignmentStatusAsync(id);
    }
}