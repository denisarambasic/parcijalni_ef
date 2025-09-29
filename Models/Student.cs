using System.ComponentModel.DataAnnotations;

namespace EF_CodeFirst.Models;

public class Student
{
    [Key]
    public int StudentId { get; set; }

    [Required]
    public required string StudentName { get; set; }

    [Required]
    public required DateTime DateOfBirth { get; set; }

    public decimal Height { get; set; }

    public float Weight { get; set; }

    public virtual ICollection<Grade> Grades { get; set; }
}
