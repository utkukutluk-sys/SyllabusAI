using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syllabus.Core.Entities
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public ICollection<Student> Students { get; set; }
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }
    }
}
