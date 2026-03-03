using System.Xml.Schema;

namespace MorningPractice03._03;

public class University
{
    private List<Course> _courses = new List<Course>();
    private Dictionary<int, Student> _students = new Dictionary<int, Student>();
    private int _idForNewStudent;
    private Queue<int> _studentsEnrollment = new Queue<int>(); // this is Queue of Id's of students
    private Queue<Course> _studentsEnrollmentCourse = new Queue<Course>();
    private Stack<string> _historyOfEnrollments = new Stack<string>();

    public University(List<Course> courses, Dictionary<int,Student> students)
    {
        _courses = courses;
        _students = students;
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
        _historyOfEnrollments.Push($"Student with id - {_idForNewStudent} has been registered into university");
        _idForNewStudent++;
    }

    public void EnrollStudent(int id, Course course)
    {
        if (!_courses.Contains(course))
        {
            throw new Exception("University doesn't have this course");
        }

        if (!_students.TryGetValue(id, out Student student))
        {
            throw new Exception("University doesn't have this student");
        }
        student.EnrolledCourses.Add(course);
    }

    public void PutStudentIntoEnrollment(int id , Course course)
    {
        if (!_courses.Contains(course))
        {
            throw new Exception("University doesn't have this course");
        }

        if (!_students.TryGetValue(id, out Student student))
        {
            throw new Exception("University doesn't have this student");
        }

        _studentsEnrollment.Enqueue(id);
        _studentsEnrollmentCourse.Enqueue(course);
    }

    public void EnrollNextStudent()
    {
        if (_studentsEnrollment.Count == 0) return;
        _historyOfEnrollments.Push($"Student {_studentsEnrollment.Peek()} has been dequeued and is being enrolled into {_studentsEnrollmentCourse.Peek()}");
        _historyOfEnrollments.Push($"Student {_studentsEnrollment.Peek()} has been enrolled into {_studentsEnrollmentCourse.Peek()}");
        EnrollStudent(_studentsEnrollment.Dequeue(),_studentsEnrollmentCourse.Dequeue());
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

    public void ShowCoursesOfStudent(int id)
    {
        if (!_students.TryGetValue(id, out Student student))
        {
            throw new Exception("University doesn't have this student");
        }

        Console.WriteLine($"Courses of {student.Name} with id - {id}");
        foreach (Course course in student.EnrolledCourses)
        {
            Console.WriteLine(course.GetInfo());
        }
    }

    public void ShowHistory()
    {
        foreach (string text in _historyOfEnrollments)
        {
            Console.WriteLine(text);
        }
    }
}