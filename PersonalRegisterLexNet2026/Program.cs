
namespace PersonalRegisterLexNet2026
{
    internal class Program
    {
        private static Payroll _payroll = new Payroll();
        static void Main(string[] args)
        {

            Payroll payroll = new Payroll();
            Employee emp = new Employee("Kalle", 35000);
            payroll.AddEmployee(emp);

            List<Employee> employees = payroll.GetEmployees();

            foreach (Employee employee in employees)
            {
                Console.WriteLine($"Name: {employee.Name} Salary: {employee.Salary}");
            }

            //employees = null!;            
            employees[0].Name = "Anna"; 

            List<Employee> employees2 = payroll.GetEmployees();

            foreach (Employee employee in employees2)
            {
                Console.WriteLine($"Name: {employee.Name} Salary: {employee.Salary}");
            }



            SeedData();

            do
            {
                ShowMainMenu();

                string input = Console.ReadLine() ?? string.Empty;
                switch (input)
                {
                    case "1":
                        break;
                    case "2":
                        PrintEmployees(); 
                        break;
                    case "Q":
                        Environment.Exit(0); 
                        break; 
                    default:
                        break;
                }
            }
            while (true);
        }

        private static void PrintEmployees()
        {
            List<Employee> employees = _payroll.GetEmployees();

            foreach (Employee employee in employees)
            {
                Console.WriteLine($"Name: {employee.Name} Salary: {employee.Salary}");
            }
        }

        private static void ShowMainMenu()
        {
            Console.WriteLine($"1.Add{Environment.NewLine}2.Print{Environment.NewLine}Q.Exit");
        }

        private static void SeedData()
        {
            _payroll.AddEmployee("Nisse", 25000);
            _payroll.AddEmployee("Anna", 30000);
            _payroll.AddEmployee("Anders", 35000);
            _payroll.AddEmployee("Stina", 40000);
            _payroll.AddEmployee("Stig", 45000);
            _payroll.AddEmployee("Åsa", 50000);
        }
    }
}
