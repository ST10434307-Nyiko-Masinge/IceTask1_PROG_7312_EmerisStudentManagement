using System.ComponentModel.DataAnnotations;

namespace EmerisStudentManagement_IceTask1_Prog7312.Models;

/// <summary>
/// Represents one student record stored by the college.
/// </summary>
public class Student
{
    // The student number is used as the unique identifier when searching or removing.
    [Required(ErrorMessage = "Student number is required.")]
    [Display(Name = "Student number")]
    public string StudentNumber { get; set; } = string.Empty;

    // A student's first name is required so records are meaningful and sortable.
    [Required(ErrorMessage = "First name is required.")]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    // A student's last name is required and is the primary sort field.
    [Required(ErrorMessage = "Last name is required.")]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    // Programme is optional because a student may not yet have selected one.
    public string Programme { get; set; } = string.Empty;
}
