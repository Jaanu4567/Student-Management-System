using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Display(Name = "Roll Number")]
    public string RollNumber { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string Course { get; set; } = string.Empty;

    [Range(1, 8)]
    public int Semester { get; set; }

    [Range(0, 100)]
    [Display(Name = "Attendance %")]
    public decimal AttendancePercentage { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Admission Date")]
    public DateTime AdmissionDate { get; set; } = DateTime.Today;
}
