using PersonalRegisterLexNet2026.Abstractions;
using PersonalRegisterLexNet2026.Helpers;

namespace PersonalRegisterLexNet2026
{
    internal class Program
    {
        private static IPayroll _payroll = new Payroll();
        private static IUI _ui = new ConsoleUI(); 
        static void Main(string[] args)
        {
            SeedData();

            do
            {
                ShowMainMenu();

                string input = _ui.GetInput();
                switch (input)
                {
                    case MenuHelpers.Add:
                        AddEmployee();
                        break;
                    case MenuHelpers.Print:
                        PrintEmployees();
                        break;
                    case MenuHelpers.Quit:
                        Environment.Exit(0);
                        break;
                    default:
                        break;
                }
            }
            while (true);
        }

        private static void AddEmployee()
        {
            string name = Util.AskForString("Name");
            uint salary = Util.AskForUInt("Salary"); 

            _payroll.AddEmployee(name, salary); 
        }

        private static void PrintEmployees()
        {
            var employees = _payroll.GetEmployees();

            foreach (Employee employee in employees)
            {
                _ui.Print(employee.ToString());
            }
        }

        private static void ShowMainMenu()
        {
            _ui.Print($"{MenuHelpers.Add}.Add{Environment.NewLine}" +
                $"{MenuHelpers.Print}.Print{Environment.NewLine}" +
                $"{MenuHelpers.Quit}.Exit");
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
