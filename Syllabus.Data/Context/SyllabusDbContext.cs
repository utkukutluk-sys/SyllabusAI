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
        public DbSet<Section> Sections { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            base.OnModelCreating(modelbuilder);

            modelbuilder.Entity<Enrollment>()
                .HasKey(e => new { e.StudentId, e.SectionId });

      
            modelbuilder.Entity<Course>()
                .HasMany(i => i.Sections)
                .WithOne(y => y.Course)
                .HasForeignKey(j => j.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            

            modelbuilder.Entity<Instructor>()
                .HasMany(i => i.Sections)
                .WithOne(y => y.Instructor)
                .HasForeignKey(j => j.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);


            modelbuilder.Entity<Section>()
                .HasIndex(s => new { s.CourseId, s.SectionNo })
                .IsUnique();

            modelbuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(j => j.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelbuilder.Entity<Enrollment>()
                .HasOne(e => e.Section)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(j => j.SectionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelbuilder.Entity<Enrollment>()
                .HasIndex(e => new { e.StudentId, e.CourseId,e.SectionType })
                .IsUnique();

            /*var alreadyExists = student.Enrollments
          .Any(e =>
        e.Section.CourseId == newSection.CourseId &&
        e.Section.SectionType == newSection.SectionType);

            if (alreadyExists)
            {
                throw new Exception("Bu derste bu tipte bir section zaten alınmış!");
            ,Service Layer'a bubu ekle bu şekilde o kursun section type ına ait iki farklı section seçilmeye kalkarsa hata verir.*/
            }






        }
    }

