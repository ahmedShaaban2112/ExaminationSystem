using ExaminationSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ExaminationSystem.Data
{
    public class Context : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Choice> Choices { get; set; }
        public DbSet<ExamQuestion> ExamQuestions { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamStudent> ExamStudents { get; set; }   
        public DbSet<Instructor> Instructors { get; set; }  
        public DbSet<Student> Students { get; set; }  
        public DbSet<StudentAnswer> StudentAnswers { get; set; }  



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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExamStudent>()
                .HasKey(ex => new { ex.ExamId, ex.StudentId });

            modelBuilder.Entity<ExamQuestion>()
                .HasKey(eq => new { eq.ExamId, eq.QuestionId });

            modelBuilder.Entity<StudentAnswer>()
                .HasKey(sa => new { sa.ExamId, sa.StudentId, sa.QuestionId });
        }
    }
}