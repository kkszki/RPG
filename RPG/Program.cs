using RPG.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Harcos harcos1 = new Harcos("Artúr",10,"Ak-47",2);
            Harcos harcos2 = new Harcos("Lancelot", 10, "Tank", 5);

           

            while (0 != harcos2.Hp)
            {
                harcos1.Tamadas(harcos2);

                harcos2.Allapot();

                Console.WriteLine("Újabb támadás");
            }

       
        }
    }
}
