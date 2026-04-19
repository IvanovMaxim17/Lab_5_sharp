using System;
using Lab_5_csharp;

namespace GeometryApp
{
    class Program
    {
        static void ShowInfo(Strings strObj)
        {
            Console.WriteLine("Рядок: " + strObj.Value);
            Console.WriteLine("Довжина: " + strObj.Length());
            Console.WriteLine("Кількість символів: " + strObj.CountSymbol());
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Strings baseStr = new Strings("banana");
            Symbols symStr = new Symbols("a*b*c*");
            UppercaseLetters upperStr = new UppercaseLetters("BBB test B");

            ShowInfo(baseStr);
            ShowInfo(symStr);
            ShowInfo(upperStr);
        }
    }
}
