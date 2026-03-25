using Syllabus.Core.Entities;
using Syllabus.Core.Interfaces;
using Syllabus.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;


namespace Syllabus.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SyllabusDbContext _dbcontext;
        private IRepository<Student> _students;
        private IRepository<Instructor> _instructors;
        private IRepository<Course> _courses;
        private IRepository<Section> _sections;
        private IRepository<Enrollment> _enrollments;

        public UnitOfWork(SyllabusDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public IRepository<Student> StudentRepository => _students ??= new Repository<Student>(_dbcontext);


        public IRepository<Instructor> InstructorRepository => _instructors ??= new Repository<Instructor>(_dbcontext);

        public IRepository<Course> CourseRepository => _courses ??= new Repository<Course>(_dbcontext);
        public IRepository<Section> SectionRepository => _sections ??= new Repository<Section>(_dbcontext);
        public IRepository<Enrollment> EnrollmentRepository => _enrollments ??= new Repository<Enrollment>(_dbcontext);



        public async Task ExecuteInTransactionAsync(Func<Task> action)
        {
            await using var transaction = await _dbcontext.Database.BeginTransactionAsync();
            try
            {
                await action();
                await _dbcontext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public int SaveChanges()
        {
            return _dbcontext.SaveChanges();
        }
    }
}
