
namespace PersonalRegisterLexNet2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Robot robot = new Robot("R2D2", 25, 52000);
            //robot._name = 
            Console.WriteLine(robot.GetName());
            robot.SetName("C3P0"); 
            string name = robot.GetName();
            Console.WriteLine(name);
            robot.Age = 1;
            Console.WriteLine(robot.Age);
            //robot.Salary = 50000;
            Console.WriteLine(robot.Salary);
        }
    }
}
