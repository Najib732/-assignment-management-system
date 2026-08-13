using AssignmentManagment.DTO;
using AssignmentManagment.Repo;

namespace AssignmentManagment.Services;

public class SubmissionAssignmentService
{
    private readonly ISubmissionAssignmentRepo _repo;

    public SubmissionAssignmentService(ISubmissionAssignmentRepo repo)
    {
        _repo = repo;
    }

    public async Task<List<SubmissionAssignmentResponseDTO>> GetAllSubmissions()
    {
        return await _repo.GetAsyncRepo();
    }

    public async Task<List<SubmissionAssignmentResponseDTO>> GetSubmissionsForStudent(int studentId)
    {
        return await _repo.GetByStudentIdAsync(studentId);
    }

    public async Task<SubmissionAssignmentResponseDTO> GetSubmissionById(int id)
    {
        var result = await _repo.GetAsyncIdRepo(id);

        if (result == null)
        {
            throw new KeyNotFoundException($"SubmissionAssignment with Id {id} not found.");
        }

        return result;
    }

    public async Task<SubmissionAssignmentResponseDTO> CreateSubmission(SubmissionAssignmentDTO dto)
    {
        return await _repo.SetSubmissionAssignmentAsyncRepo(dto);
    }

    public async Task<SubmissionAssignmentResponseDTO> UpdateSubmission(UpdateSubmissionAssignmentDTO dto)
    {
        return await _repo.UpdateSubmissionAssignmentAsyncRepo(dto);
    }

    public async Task<bool> DeleteSubmission(int id)
    {
        return await _repo.DeleteSubmissionAssignmentAsync(id);
    }
}