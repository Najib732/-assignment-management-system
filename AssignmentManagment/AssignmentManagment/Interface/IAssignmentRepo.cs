using AssignmentManagment.DTO;

namespace AssignmentManagment.Repo;

public interface IAssignmentRepo
{
    Task<List<AssignmentResponseDTO>> GetAsyncRepo();
    Task<AssignmentResponseDTO?> GetAsyncIdRepo(int id);
    Task<AssignmentResponseDTO> SetAssignmentAsyncRepo(AssignmentDTO dto);
    Task<AssignmentResponseDTO> UpdateAssignmentAsyncDTO(UpdateAssignmentDTO dto);
    Task<bool> DeleteAssignmentAsync(int id);
}