using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syllabus.Core.Entities
{
    public class Section
    {
        public int SectionId { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }
        public int SectionNo { get; set; }
        public SectionType SectionType { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
    }
    public enum SectionType
    {
        Theoretical = 0,
        Lab = 1
    }
}
