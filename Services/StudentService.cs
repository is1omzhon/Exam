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

    public void AddMany(List<Student> students)
    {
        if(students == null || students.Count == 0)
        {
            Console.WriteLine("Xato: ruyxat buw bulmasligi kerak!");
            return;
        }

        int addedCount = 0;

        foreach(var student in students)
        {   
            AddStudent(student);
            addedCount++;
        }

        Console.WriteLine($"{addedCount} ta student quswildi!");
    }

    public Student? GetStudentById(int id)
    {
        return MockData.Students.FirstOrDefault(p => p.Id == id);
    }

    List<Student> IStudentService.GetAllStudents()
    {
        return MockData.Students;
    }

    public void PrintStudents()
    {
        if (MockData.Students.Count == 0)
        {
            Console.WriteLine("Ro'yxat bo'sh");
            return;
        }

        foreach (var st in MockData.Students)
        {
            Console.WriteLine($"Id : {st.Id}, Name : {st.Name}, Age : {st.Age}");
        }
    }

    public void PrintStudent(Student student)
    {
        if(student == null)
        {
            Console.WriteLine("Xato: Student null");
            return;
        }

        Console.WriteLine(student);
    }
}