using ExaminationSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ExaminationSystem.Data
{
    public class Context : DbContext
    {
        public DbSet<Course> courses {get; set;}
        public DbSet<Question> questions {get; set;}
        public DbSet<Choice> choices {get; set;}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                 @"Server=DEVTHINKPAD16\SQLSERVER2022;
                   Initial Catalog=ExaminationSystemDb;
                   Integrated Security=True;
                   TrustServerCertificate=True;"
            ).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            .LogTo(log => Debug.WriteLine(log), LogLevel.Information);
        }
    }
}
