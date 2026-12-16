
namespace PersonalRegisterLexNet2026
{
    internal class Program
    {
        private static Payroll _payroll = new Payroll();
        static void Main(string[] args)
        {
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
                        break;
                    case "Q":
                        break; 
                    default:
                        break;
                }
            }
            while (true);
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
