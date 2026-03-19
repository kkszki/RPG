using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG.Models
{
    internal class Harcos
    {
        private string nev;
        private int hp;
        private string fegyver;
        private int sebzes;

        public string Nev { get => nev; set => nev = value; }
        public int Hp { get => hp; set => hp = value; }
        public string Fegyver { get => fegyver; set => fegyver = value; }
        public int Sebzes { get => sebzes; set => sebzes = value; }

        public Harcos(string nev, int hp, string fegyver, int sebzes)
        {
            Nev = nev;
            Hp = hp;
            Fegyver = fegyver;
            Sebzes = sebzes;
        }

        public void Tamadas(Harcos megtamadni)
        {
            megtamadni.hp-=sebzes;
            Console.WriteLine($"Megtamadott: {megtamadni.nev}, Sebzés mértéke: {sebzes}");

        }

        public void Eleteronoveles()
        {
            hp++;
        }
        public void Allapot()
        {
            Console.WriteLine($"Név: {nev}, Hp: {hp}");
        }
    }
}
