using AutoMapper;
using Syllabus.Core.DTOs;
using Syllabus.Core.Entities;

namespace SyllabusAI.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile() { 
        CreateMap<Student, StudentDto>().ReverseMap();
        CreateMap<Instructor, InstructorDto>().ReverseMap();
        CreateMap<Course, CourseDto>().ReverseMap();
        CreateMap<Section, SectionDto>().ReverseMap();
        CreateMap<Enrollment, EnrollmentDto>().ReverseMap();


        }
        

    }
}
