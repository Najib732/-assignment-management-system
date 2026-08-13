using AssignmentManagment.DTO;

namespace AssignmentManagment.Repo;

public interface ISubmissionAssignmentRepo
{
    Task<List<SubmissionAssignmentResponseDTO>> GetAsyncRepo();
    Task<List<SubmissionAssignmentResponseDTO>> GetByStudentIdAsync(int studentId);
    Task<SubmissionAssignmentResponseDTO?> GetAsyncIdRepo(int id);
    Task<SubmissionAssignmentResponseDTO> SetSubmissionAssignmentAsyncRepo(SubmissionAssignmentDTO dto);
    Task<SubmissionAssignmentResponseDTO> UpdateSubmissionAssignmentAsyncRepo(UpdateSubmissionAssignmentDTO dto);
    Task<bool> DeleteSubmissionAssignmentAsync(int id);
}