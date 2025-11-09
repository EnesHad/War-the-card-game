using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vojna
{
    internal class Igralec
    {
        private string ime;
        private Kup mojeKarte;
        private Random random;
        private Kup stranskiKup;
        public int ŠteviloZmaganihKart => stranskiKup.Count;
        public string Ime => ime;
        public int ŠtevecKart => mojeKarte.Count;
        public int ŠtevecKartStranski => stranskiKup.Count;

        public Igralec(string ime, Random r)
        {
            this.ime = ime;
            this.random = r;
            mojeKarte = new Kup();
            stranskiKup = new Kup(); // shranjevanje zmaganih rund
        }

        public void DodajNaStranskiKup(IEnumerable<Karta> karte)
        {
            stranskiKup.AddRange(karte); // doda karte na stranski kup
        }

        public void VzemiKarto(Karta k)
        {
            mojeKarte.Add(k);
        }

        public Karta DajZgornjoKarto()
        {
            return mojeKarte.Deli();
        }

        public IEnumerable<string> Imena()
        {
            List<string> imena = new List<string>();
            for (int i = 0; i < mojeKarte.Count; i++)
                imena.Add(mojeKarte.Peek(i).Ime);
            return imena;
        }

        public void DodajKarteNaDno(IEnumerable<Karta> karte)
        {
            foreach (var k in karte)
                mojeKarte.Add(k);
        }
    }
}