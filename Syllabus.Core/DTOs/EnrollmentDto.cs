using Syllabus.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syllabus.Core.DTOs
{
    public class EnrollmentDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentSurname { get; set; }

        public int SectionId { get; set; }
        public int SectionNo { get; set; }
        public SectionType SectionType { get; set; }

        public string CourseName { get; set; }
        public string CourseCode { get; set; }
    }
}
