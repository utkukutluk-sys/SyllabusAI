using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syllabus.Core.Entities
{
    public class Enrollment
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public int SectionId { get; set; }
        public Section Section { get; set; }
        public SectionType SectionType { get; set; }
        public int CourseId { get; set; }


    }
}
