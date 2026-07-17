namespace EmerisStudentManagement_IceTask1_Prog7312.Models;

/// <summary>Supplies the form, results, and student records required by the main view.</summary>
public class StudentManagerViewModel
{
    public Student NewStudent { get; set; } = new();
    public int? InsertPosition { get; set; }
    public string SearchStudentNumber { get; set; } = string.Empty;
    public Student? SearchResult { get; set; }
    public string? Message { get; set; }
    public CustomList<Student> Students { get; set; } = new();
}
