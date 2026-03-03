using System.Xml.Schema;

namespace MorningPractice03._03;

public class University
{
    private List<Course> _courses = new List<Course>();
    private Dictionary<int, Student> _students = new Dictionary<int, Student>();
    private int _idForNewStudent;
    private Queue<Student> _studentsEnrollment = new Queue<Student>();
    private Stack<string> _historyOfEnrollments = new Stack<string>();

    public University(List<Course> courses, Dictionary<int,Student> students, Queue<Student> studentsEnrollment, Stack<string> history)
    {
        _courses = courses;
        _students = students;
        _studentsEnrollment = studentsEnrollment;
        _historyOfEnrollments = history;
    }

    public bool AddCourse(Course course)
    {
        if (_courses.Contains(course))
        {
            return false;
        }
        _courses.Add(course);
        return true;
    }

    public void RegisterStudent(string name)
    {
        _students[_idForNewStudent] = new Student(_idForNewStudent, name, new List<Course>());
        _idForNewStudent++;
    }
    
    public void ShowCourses()
    {
        foreach (Course course in _courses)
        {
            Console.WriteLine(course.GetInfo());
        }
    }

    public void ShowStudents()
    {
        foreach (Student student in _students.Values)
        {
            Console.WriteLine(student.GetInfo());
        }
    }
}