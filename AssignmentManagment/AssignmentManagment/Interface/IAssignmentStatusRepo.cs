using AssignmentManagment.DTO;

namespace AssignmentManagment.Repo;

public interface IAssignmentStatusRepo
{
    Task<List<AssignmentStatusDTO>> GetAsyncRepo();
    Task<AssignmentStatusDTO?> GetAsyncIdRepo(int id);
    Task<AssignmentStatusDTO> SetAssignmentStatusAsyncRepo(AssignmentStatusDTO dto);
    Task<UpdateAssignmentStatusDTO> UpdateAssignmentStatusAsyncRepo(UpdateAssignmentStatusDTO dto);
    Task<bool> DeleteAssignmentStatusAsync(int id);
}