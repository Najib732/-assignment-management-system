using AssignmentManagment.DTO;
using AssignmentManagment.Repo;

namespace AssignmentManagment.Services;

public class AssignmentService
{
    private readonly IAssignmentRepo _repo;

    public AssignmentService(IAssignmentRepo repo)
    {
        _repo = repo;
    }

    public async Task<List<AssignmentResponseDTO>> GetAllAssignments()
    {
        return await _repo.GetAsyncRepo();
    }

    public async Task<AssignmentResponseDTO> GetAssignmentById(int id)
    {
        var result = await _repo.GetAsyncIdRepo(id);

        if (result == null)
        {
            throw new KeyNotFoundException($"Assignment with Id {id} not found.");
        }

        return result;
    }

    public async Task<AssignmentResponseDTO> CreateAssignment(AssignmentDTO dto)
    {
        return await _repo.SetAssignmentAsyncRepo(dto);
    }

    public async Task<AssignmentResponseDTO> UpdateAssignment(UpdateAssignmentDTO dto)
    {
        return await _repo.UpdateAssignmentAsyncDTO(dto);
    }

    public async Task<bool> DeleteAssignment(int id)
    {
        return await _repo.DeleteAssignmentAsync(id);
    }
}