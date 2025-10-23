using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class ContainsMethod
    {
        static void Main(string[] args)
        {
            string sentence = "Bu Bir custom Contains metodudur";
            Console.WriteLine("Axtarilan soz:");
            string search = Console.ReadLine();

            bool result = CustomContains(sentence, search);
            if (result)
            {
                Console.WriteLine("True");
            }
            else
            {
                Console.WriteLine("False");
            }

        }
        static bool CustomContains(string sentence, string search)
        {
            if (search.Length == 0)
                return true;
            if (sentence.Length == 0)
                return false;

            int a = 0;
            for (int i = 0; i < sentence.Length; i++)
            {
                char c1 = sentence[i];
                char c2 = search[i];

                if (c1 >= 65 && c2 <= 90)
                {
                    c1 = (char)(c1 + 32);
                }
                if (c2 >= 65 && c2 <= 90)
                {
                    c1 = (char)(c1 + 32);
                }
                if (c1 == ' ')
                    continue;
                if (c1 == c2)
                {
                    a++;
                    if (a == search.Length)
                        return true;
                }
                else
                {
                    a = 0;
                }
                if (c1 == search[0])
                {
                    a = 1;


                }


            }
            return false;

        }
    }
}

