using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Substringmethod
    {
        static void Main (string[] args)
        {
            string sentence = "Bu bir taskdir";
            Console.WriteLine("Baslangic indeks:");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Kesmek istediyiniz hissenin indeksi:");
            int b = int.Parse(Console.ReadLine());
            string result = CustomSubstring(sentence, a, b);
            Console.WriteLine(result);
        }
        static string CustomSubstring (string sentence, int a, int b)
        {
            string newText = "";
            for (int i = 0; i < a + b  && i < sentence.Length; i++)
            {
                if (a>= 0 && b<= sentence.Length)
                {
                    newText += sentence[i];
                }
            }
            return newText;
        }
    }
}
