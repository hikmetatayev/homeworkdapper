using System.ComponentModel.DataAnnotations;

public class Teacher
{
    public int Id { get; set; }

    [Required]
    public string FullName { get; set; }

    public string Profession { get; set; }

    public ICollection<Student> Students { get; set; }
}