using Exam.Models;

namespace Exam.Interfaces;

public interface IStudentService
{
    void AddStudent(Student student);
    void AddMany(List<Student> students);
    List<Student> GetAllStudents();
    Student? GetStudentById(int id);
    void PrintStudents();
    void PrintStudent(Student student);
}