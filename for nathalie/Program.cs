using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace for_nathalie
{
    internal class Program
    {
        static void Main(string[] args)
        {
            oppgave1();
            oppgave2();
            oppgave3();
        }

        static void oppgave1()
        {
            int alder = 20;
            Console.WriteLine(alder);
        }

        static void oppgave2()
        {
            double pris1 = 2845;
            double pris2 = 3889;
            double sum = pris1 + pris2;
            Console.WriteLine(sum); 
        }

        static void oppgave3()
        {
            int hore = 0;
            for (int i = 1; i <= 100; i++)
            {
                hore += i;    
                Console.WriteLine(hore);
            }
            Console.WriteLine("svaret er " + hore + ", nathalie");
        }
    }
}
