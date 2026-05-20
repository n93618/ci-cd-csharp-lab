using System;
using System.Collections.Generic;
using System.Linq;
using System;
using CalculatorApp;

namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();
            Console.WriteLine(calc.Add(3, 5));
        }
    }
}