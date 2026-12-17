using PersonalRegisterLexNet2026.Abstractions;
using PersonalRegisterLexNet2026.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalRegisterLexNet2026
{
    internal class Main
    {
        private IUI _ui;
        private IPayroll _payroll;

        public Main(IUI ui, IPayroll payroll)
        {
            _ui = ui;
            _payroll = payroll;
        }

        public void Run()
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
        private void AddEmployee()
        {
            string name = Util.AskForString("Name", _ui);
            uint salary = Util.AskForUInt("Salary", _ui);

            _payroll.AddEmployee(name, salary);
        }

        private void PrintEmployees()
        {
            var employees = _payroll.GetEmployees();

            foreach (Employee employee in employees)
            {
                _ui.Print(employee.ToString());
            }
        }

        private void ShowMainMenu()
        {
            _ui.Print($"{MenuHelpers.Add}.Add{Environment.NewLine}" +
                $"{MenuHelpers.Print}.Print{Environment.NewLine}" +
                $"{MenuHelpers.Quit}.Exit");
        }

        private void SeedData()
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
