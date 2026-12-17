using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalRegisterLexNet2026.Abstractions
{
    public class MockUI : IUI
    {
        public string GetInput()
        {
            return "1"; 
        }

        public void Print(string message)
        {
            Console.WriteLine("From Mock");
        }
    }
}
