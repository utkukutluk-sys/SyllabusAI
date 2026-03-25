using Syllabus.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syllabus.Core.DTOs
{
    public class SectionDto
    {
        public int SectionId { get; set; }
        public int SectionNo { get; set; }
        public SectionType SectionType { get; set; }

        public string CourseName { get; set; }   
        public string CourseCode { get; set; }   

        public string InstructorName { get; set; }  
        public string InstructorSurname { get; set; } 
    }
}
