using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KR_LINQ.Models;

[Table("students")]
public class Student
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = null!;

    [Column("group_name")]
    public string GroupName { get; set; } = null!;

    public List<Enrollment> Enrollments { get; set; } = new();
}

[Table("courses")]
public class Course
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("title")]
    public string Title { get; set; } = null!;

    [Column("credits")]
    public short Credits { get; set; }

    [Column("teacher")]
    public string Teacher { get; set; } = null!;

    public List<Enrollment> Enrollments { get; set; } = new();
}

[Table("enrollments")]
public class Enrollment
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("course_id")]
    public int CourseId { get; set; }

    [Column("grade")]
    public short? Grade { get; set; }

    [ForeignKey("StudentId")]
    public Student Student { get; set; } = null!;

    [ForeignKey("CourseId")]
    public Course Course { get; set; } = null!;
}