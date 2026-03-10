using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Design;


namespace Syllabus.Data.Context
{
    public class SyllabusDbContextFactory : IDesignTimeDbContextFactory<SyllabusDbContext>
    {
        public SyllabusDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SyllabusDbContext>();
            optionsBuilder.UseSqlServer("Server=LAPTOP-ADCLBGBF\\SQLEXPRESS;Database=SyllabusDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new SyllabusDbContext(optionsBuilder.Options);
        }
    }
}
