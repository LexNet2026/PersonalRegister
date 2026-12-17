using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalRegisterLexNet2026
{
    internal class Payroll
    {
        private List<Employee> _employees;

        public Payroll()
        {
            _employees = new List<Employee>(); 
        }

        public void AddEmployee(string name, int salary)
        {
            Employee employee = new Employee(name, salary);
            _employees.Add(employee);
        }
        public void AddEmployee(Employee emp)
        {
            _employees.Add(emp); 
        }

        public List<Employee> GetEmployees()
        {
            //ToDo: Fix this, not a good way to do it. 
            return _employees; 
        }

    }
}
