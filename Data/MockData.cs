using Exam.Models;

namespace Exam.Data;

public static class MockData
{
    public static List<Student> Students = new()
    {
        new() { Id = 1, Name = "Ali", Age = 20},
        new() { Id = 2, Name = "Vali", Age = 22},
        new() { Id = 3, Name = "Hasan", Age = 21}
    };
}