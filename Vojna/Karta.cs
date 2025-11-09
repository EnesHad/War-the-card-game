using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Vojna
{
    internal class Karta
    {
        public enum Znaki { pik, karo, srce, kriz }
        public Znaki Znak { get; set; }
        public int Vrednost { get; set; } // 1-13
        public string Ime => $"{Znak}{Vrednost}";

        public Bitmap Slika
        {
            get
            {
                string pot = $"karte/{Znak}{Vrednost}.jpg";
                if (System.IO.File.Exists(pot))
                    return new Bitmap(pot);
                else
                    return new Bitmap("karte/ozadje.jpg");
            }
        }

        public Karta(Znaki znak, int vred)
        {
            Znak = znak;
            Vrednost = vred;
        }
    }
}
