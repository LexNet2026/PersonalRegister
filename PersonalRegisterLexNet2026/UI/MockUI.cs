using PersonalRegisterLexNet2026.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalRegisterLexNet2026.UI
{
    public class MockUI : IUI
    {
        public string SetInput { private get; set; } = "1"; 
        public string GetInput()
        {
            return SetInput; 
        }

        public void Print(string message)
        {
            Console.WriteLine("From Mock");
        }
    }
}
