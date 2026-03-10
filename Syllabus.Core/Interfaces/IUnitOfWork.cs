using Syllabus.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syllabus.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Student> StudentRepository { get; }
        IRepository<Course> CourseRepository { get; }
        IRepository<Instructor> InstructorRepository { get; }
        int SaveChanges();
       Task ExecuteInTransactionAsync(Func<Task> action);
    }
}
