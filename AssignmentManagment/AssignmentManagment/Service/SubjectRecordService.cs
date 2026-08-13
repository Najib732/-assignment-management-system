using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AssignmentManagment.Repo;

namespace AssignmentManagment.Service;

public class SubjectRecordService

{
    private readonly ISubjectRecord _subjectRepo;

    public SubjectRecordService(ISubjectRecord subjectRepo)
    {
        _subjectRepo = subjectRepo;
    }

    public async Task<List<SubjectRecordDTO>> GetAsyncService()
    {
        return await _subjectRepo.GetAsyncRepo();
    }

    public async Task<SubjectRecordDTO?> GetByIdAsyncService(int id)
    {
        return await _subjectRepo.GetByIdAsyncRepo(id);
    }

    public async Task<SubjectRecordDTO?> SetAcademicYearAsyncService(SubjectRecordDTO dto)
    {
        return await _subjectRepo.SetAcademicYearAsyncRepo(dto);
    }

    public async Task<UpdateAcademicYearDTO?> UpdateAcademicYearAsyncSerivce(UpdateSubjectRecordDTO dto)
    {
        await _subjectRepo.CheckDuplicateRepo(dto);   // duplicate হলে exception throw করবে
        return await _subjectRepo.UpdateAcademicYearAsyncRepo(dto);
    }
    
    public async Task<bool> DeleteAcademicYearAsyncService(int id)
    {
        return await _subjectRepo.DeleteAcademicYearAsyncRepo(id);
    }


}