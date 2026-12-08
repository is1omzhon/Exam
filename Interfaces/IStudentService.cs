using Exam.Models;

namespace Exam.Interfaces;

public interface IStudentService
{
    void AddStudent(Student student);
    List<Student> GetAllStudents();
    Student? GetStudentById(int id);
    bool UpdateStudent(int id, Student updated);
    bool DeleteStudent(int id);
    void PrintUser();
}