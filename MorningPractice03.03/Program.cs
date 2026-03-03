namespace MorningPractice03._03;

class Program
{
    static void Main(string[] args)
    {
        Course math = new Course(101, "Groups", "Vadym");
        Console.WriteLine(math.GetInfo());
    }
}
