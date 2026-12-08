using Exam.Services;
using Exam.Models;
using Exam.Interfaces;

IStudentService service = new StudentService();
var app = new App(service);
app.Run();


