using Exam.Interfaces;

namespace Exam.Services;

public class StudentService : IStudentService 
{
    private readonly List<User> _users = new() 

    Student st1 = new Student 
    {
        Id = 1, 
        Name = "Aziz", 
        Age = 20
    };

    Student st2 = new Student 
    {
        Id = 1, 
        Name = "Aziz", 
        Age = 20
    };

    Student st3 = new Student 
    {
        Id = 1, 
        Name = "Aziz", 
        Age = 20
    };
    
    _users.Add(st1);
    _users.Add(st2);
    _users.Add(st3);

    public Student [] GetAllUsers ()
    {
        Student [] result = new Student[_users.Count]

        for (int i = 0; i < _users.Count; i++)
        {
            result [i] = Copy(_users[i])
        }
        
        return result;
    }
}