using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Syllabus.Core.Entities;





namespace Syllabus.Data.Context
{
    public class SyllabusDbContext : IdentityDbContext<IdentityUser,IdentityRole,string>

    {
        public SyllabusDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            base.OnModelCreating(modelbuilder);

            modelbuilder.Entity<Student>()
                .HasMany(i => i.Courses)
                .WithMany(y => y.Students);


            modelbuilder.Entity<Instructor>()
                .HasMany(i => i.InstructorCourses)
                .WithOne(y => y.Instructor)
                .HasForeignKey(j => j.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);
                
               
        }
    }
}
