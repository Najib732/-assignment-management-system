

using AssignmentManagment.Data;
using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;


    public interface IClass
    {
        Task<List<ClassDTO>> GetAsync();
        Task<ClassDTO?> GetByIdAsync(int id);
        Task<bool> CheckDuplicateRepo(string name);
        Task<ClassDTO?> SetClassAsync(string name);
        Task<UpdateClassDto?> UpdateClassAsync(UpdateClassDto dto);
        Task<bool> DeleteClassAsync(int id);
    }
