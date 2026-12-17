namespace PersonalRegisterLexNet2026
{
    internal interface IPayroll
    {
        void AddEmployee(Employee emp);
        void AddEmployee(string name, uint salary);
        IReadOnlyList<Employee> GetEmployees();
    }
}