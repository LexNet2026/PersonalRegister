using PersonalRegisterLexNet2026.Abstractions;
using PersonalRegisterLexNet2026.Helpers;
using PersonalRegisterLexNet2026.UI;

namespace PersonalRegisterLexNet2026
{
    internal class Program
    { 
        static void Main(string[] args)
        {
            IUI ui = new ConsoleUI();
            IPayroll payroll = new Payroll(); 
            Main main = new Main(ui, payroll);
            main.Run(); 
        }

        
    }
}
