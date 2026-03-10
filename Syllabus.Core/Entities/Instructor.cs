using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syllabus.Core.Entities
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        public string InstructorName { get; set; }
        public string InstructorSurname { get; set; }
        public string InstructorEmail { get; set; }
        public string InstructorPassword { get; set; }

        public ICollection<Course> InstructorCourses { get; set; }
    }
}
