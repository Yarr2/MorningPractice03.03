namespace MorningPractice03._03;

public class Course
{
    private int _id;
    public int Id { get => _id; }

    private string _name;

    public string Name => _name;

    private string _teacher;

    public string Teacher => _teacher;

    public Course(int id, string name, string teacher)
    {
        _id = id;
        _name = name;
        _teacher = teacher;
    }

    public static bool operator ==(Course left, Course right)
    {
        return (left.Name == right.Name && left.Teacher == right.Teacher && left.Id == right.Id);
    }

    public static bool operator !=(Course left, Course right)
    {
        return (!(left.Name == right.Name && left.Teacher == right.Teacher && left.Id == right.Id));
    }
    public string GetInfo()
    {
        return $"Course name - {Name},Id - {Id},teacher - {Teacher}";
    }
}