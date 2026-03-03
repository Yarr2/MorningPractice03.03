namespace MorningPractice03._03;

class Program
{
    static void Main(string[] args)
    {
        University university = new University(new List<Course>(),new Dictionary<int,Student>(),new Queue<Student>(),new Stack<string>());
        
        university.AddCourse(new Course(101, "Groups", "Vadym"));
        university.AddCourse(new Course(104, "OOP", "Illia"));
        university.ShowCourses();
        
        university.RegisterStudent("Yarema");
        university.RegisterStudent("Rostik");
        university.RegisterStudent("Ignat");
        university.ShowStudents();

    }
}
