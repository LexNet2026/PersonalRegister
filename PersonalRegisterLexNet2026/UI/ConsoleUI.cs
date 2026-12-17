using PersonalRegisterLexNet2026.Abstractions;

namespace PersonalRegisterLexNet2026.UI
{
    public class ConsoleUI : IUI
    {
        public void Print(string message)
        {
            Console.WriteLine(message);
        }

        public string GetInput()
        {
            return Console.ReadLine() ?? string.Empty;
        }
    }
}
