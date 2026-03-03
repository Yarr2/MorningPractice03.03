namespace MorningPractice03._03;

public class Student
{
    private int _id;
    public int Id { get => _id; }

    private string _name;

    public string Name => _name;

    private List<Course> _enrolledCourses = new List<Course>();

    public List<Course> EnrolledCourses
    {
        get => _enrolledCourses;
    }

    public Student(int id, string name, List<Course> enrolledCourses)
    {
        _id = id;
        _name = name;
        _enrolledCourses = enrolledCourses;
    }

    public string GetInfo()
    {
        return $"Id - {Id}, name - {Name}, courses - {EnrolledCourses}"; // fix getinfo
    }
}