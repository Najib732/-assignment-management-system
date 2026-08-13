using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface ISubjectRecord
{
   Task<List<SubjectRecordDTO>> GetAsyncRepo();
    Task<SubjectRecordDTO?> GetByIdAsyncRepo(int id);
    Task<SubjectRecordDTO?> SetAcademicYearAsyncRepo(SubjectRecordDTO dto);
    Task<UpdateAcademicYearDTO?> UpdateAcademicYearAsyncRepo(UpdateSubjectRecordDTO dto);
    Task<bool> DeleteAcademicYearAsyncRepo(int id);
    Task<bool> CheckDuplicateRepo(UpdateSubjectRecordDTO dto);
}