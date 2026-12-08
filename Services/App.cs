using Exam.Models;
using Exam.Interfaces;

namespace Exam.Services;

public class App
{
    private readonly IStudentService _service;
    public App(IStudentService service)
    {
        _service = service;
    }

    public void Run()
    {
        Console.WriteLine("\n Barcha studentlarni chaqiriw!");
        _service.PrintStudents();

        Console.WriteLine("\n Add Student!");
        _service.AddStudent(new Student {Name = "Ali", Age = 23});

        Console.WriteLine("\n AddMany");
        _service.AddMany(new List<Student>
        {
            new Student {Name = "Vali", Age = 30},
            new Student {Name = "Sobir", Age = 20}
        });
        _service.PrintStudents();

        Console.WriteLine("\n GetById");
        var st1 = _service.GetStudentById(1);
        if(st1 != null)
            _service.PrintStudent(st1);
    }
}