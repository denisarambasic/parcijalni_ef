using EF_CodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_CodeFirst.Data;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Grade> Grades { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt)
    {
        
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        //Dodavanje DataTypov-a za StudentName, GradeName, Section

        modelBuilder.Entity<Student>(entity =>
        {
            entity.Property(p => p.StudentName)
                .HasColumnType("nchar(50)");
        });


        modelBuilder.Entity<Grade>(entity =>
        {
            entity.Property(p => p.GradeName)
                .HasColumnType("nvarchar(50)");

            entity.Property(p => p.Section)
                .HasColumnType("nvarchar(50)");
        });

        //Punjenje podacima tablice "seed-anje"
        modelBuilder.Entity<Student>()
            .HasData(
                new Student { StudentId = 1, StudentName = "Stipe Stipić", DateOfBirth = new DateTime(1985, 8, 15), Height = 1.90M, Weight = 95.5f },
                new Student { StudentId = 2, StudentName = "Mate Matić", DateOfBirth = new DateTime(1991, 6, 10), Height = 1.80M, Weight = 85.0f }
            );

        modelBuilder.Entity<Grade>()
            .HasData(
                new Grade { GradeId = 1, GradeName = "Odličan", Section = "Matematika", StudentId = 1 },
                new Grade { GradeId = 2, GradeName = "Vrlo Dobar", Section = "Matematika", StudentId = 2 },
                new Grade { GradeId = 3, GradeName = "Dobar", Section = "Engleski", StudentId = 1 },
                new Grade { GradeId = 4, GradeName = "Dovoljan", Section = "Njemači", StudentId = 2 },
                new Grade { GradeId = 5, GradeName = "Odličan", Section = "Povijest", StudentId = 2 },
                new Grade { GradeId = 6, GradeName = "Vrlo Dobar", Section = "Informatika", StudentId = 1 },
                new Grade { GradeId = 7, GradeName = "Dobar", Section = "Zemljopis", StudentId = 1 }
            );


        base.OnModelCreating(modelBuilder);
    }
}
