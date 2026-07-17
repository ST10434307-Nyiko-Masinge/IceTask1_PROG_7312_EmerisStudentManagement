namespace EmerisStudentManagement_IceTask1_Prog7312.Models;

/// <summary>
/// Keeps student records for the lifetime of the running application and exposes
/// operations that use the custom list implementation.
/// </summary>
public class StudentRepository
{
    private readonly CustomList<Student> _students = new();

    public CustomList<Student> Students => _students;

    public bool StudentNumberExists(string studentNumber) =>
        _students.Find(student => student.StudentNumber.Equals(studentNumber, StringComparison.OrdinalIgnoreCase)) is not null;

    public void Add(Student student) => _students.Add(student);

    public void Insert(int position, Student student) => _students.Insert(position, student);

    public Student? Search(string studentNumber) =>
        _students.Find(student => student.StudentNumber.Equals(studentNumber, StringComparison.OrdinalIgnoreCase));

    public bool Remove(string studentNumber) =>
        _students.Remove(student => student.StudentNumber.Equals(studentNumber, StringComparison.OrdinalIgnoreCase));

    public void SortByName() => _students.Sort((left, right) =>
    {
        int lastNameComparison = string.Compare(left.LastName, right.LastName, StringComparison.OrdinalIgnoreCase);
        return lastNameComparison != 0
            ? lastNameComparison
            : string.Compare(left.FirstName, right.FirstName, StringComparison.OrdinalIgnoreCase);
    });
}
