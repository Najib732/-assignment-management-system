using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AutoMapper;

namespace AssignmentManagment.AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<AcademicYear, AcademicYearDTO>().ReverseMap();
        CreateMap<AcademicYear, UpdateAcademicYearDTO>().ReverseMap();

        CreateMap<Class, ClassDTO>().ReverseMap();
        CreateMap<Class, UpdateClassDto>().ReverseMap();

        CreateMap<Section, SectionDTO>().ReverseMap();
        CreateMap<Section, UpdateSectionDTO>().ReverseMap();

        CreateMap<Course, CourseDTO>().ReverseMap();
        CreateMap<Course, UpdateCourseDTO>().ReverseMap();

        CreateMap<Subject, SubjectDTO>().ReverseMap();
        CreateMap<Subject, UpdateSubjectDTO>().ReverseMap();

        CreateMap<CourseType, CourseTypeDTO>().ReverseMap();
        CreateMap<CourseType, UpdateCourseTypeDTO>().ReverseMap();

        CreateMap<SectionRecord, SectionRecordDTO>().ReverseMap();
        CreateMap<SectionRecord, UpdateSectionRecordDTO>().ReverseMap();


        CreateMap<User, UserDTO>()
            .ForMember(dest => dest.UserTypeName, opt => opt.MapFrom(src => src.UserType != null ? src.UserType.TypeName : string.Empty))
            .ReverseMap();
        CreateMap<User, UpdateUserDTO>().ReverseMap();

        CreateMap<UserType, UserTypeDTO>().ReverseMap();
        CreateMap<UserType, UpdateUserTypeDTO>().ReverseMap();

        CreateMap<StudentAcademicProfile, StudentAcademicProfileDTO>().ReverseMap();
        CreateMap<StudentAcademicProfile, UpdateStudentAcademicProfileDTO>().ReverseMap();

        CreateMap<TeacherAcademicProfile, TeacherAcademicProfileDTO>().ReverseMap();
        CreateMap<TeacherAcademicProfile, UpdateTeacherAcademicProfileDTO>().ReverseMap();

        CreateMap<Assignment, AssignmentDTO>().ReverseMap();
        CreateMap<Assignment, UpdateAssignmentDTO>().ReverseMap();

        CreateMap<SubmissionAssignment, SubmissionAssignmentDTO>().ReverseMap();

        CreateMap<SubmissionAssignment, UpdateSubmissionAssignmentDTO>().ReverseMap();
        CreateMap<SubmissionAssignment, SubmissionAssignmentResponseDTO>();
        CreateMap<Assignment, AssignmentResponseDTO>();

        CreateMap<SubjectRecordDTO, SubjectRecord>();
        CreateMap<SubjectRecord, SubjectRecordDTO>();
        
        CreateMap<AssignmentStatus, AssignmentStatusDTO>().ReverseMap();

        CreateMap<AssignmentStatus, UpdateAssignmentStatusDTO>().ReverseMap();
    }
}