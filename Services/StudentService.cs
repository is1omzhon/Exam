using Exam.Interfaces;
using Exam.Models;
using Exam.Data;
using System.Security.Cryptography;

namespace Exam.Services;

public class StudentService : IStudentService
{
    public void AddStudent(Student student)
    {
        if (student == null)
        {
            Console.WriteLine("Xato: student null bulish mm emas!!!");
            return;
        }

        if (string.IsNullOrWhiteSpace(student.Name))
        {
            Console.WriteLine("Xato: Name bush bulmasligi kerak!");
        }
        if (student.Age <= 0 || student.Age > 150)
        {
            Console.WriteLine("Xato: Age 1 dan 150gacha bulishi kerak!!!");
        }

        student.Id = MockData.Students.Count + 1;
        MockData.Students.Add(student);
        Console.WriteLine($"{student.Name} nomli student ruyxatga qushildi!");
    }

    public bool DeleteStudent(int id)
    {
        throw new NotImplementedException();
    }


    public Student? GetStudentById(int id)
    {
        throw new NotImplementedException();
    }

    public bool UpdateStudent(int id, Student updated)
    {
        throw new NotImplementedException();
    }

    List<Student> IStudentService.GetAllStudents()
    {
        return MockData.Students;
    }

    public void PrintUser()
    {
        if (MockData.Students.Count == 0)
        {
            Console.WriteLine("Ro'yxat bo'sh");
            return;
        }

        foreach (var st in MockData.Students)
        {
            Console.WriteLine(
            $"""
            Id : {st.Id},
            Name : {st.Name},
            Age : {st.Age}
            """
            );
        }
    }
}