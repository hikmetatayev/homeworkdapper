using homeworkdapper.Models;
using System.ComponentModel.DataAnnotations;

public class Student
{
    public int Id { get; set; }

    [Required]
    public string FullName { get; set; }

    public int Age { get; set; }

    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; }
}