namespace MorningPractice03._03;

public class Student
{
    private int _id;
    public int Id { get => _id; }

    private string _name;

    public string Name => _name;

    public List<Course> EnrolledCourses = new List<Course>();

    

    public Student(int id, string name, List<Course> enrolledCourses)
    {
        _id = id;
        _name = name;
        EnrolledCourses = enrolledCourses;
    }

    public string GetInfo()
    {
        return $"Id - {Id}, name - {Name}, courses - {EnrolledCourses}"; // fix getinfo
    }
}