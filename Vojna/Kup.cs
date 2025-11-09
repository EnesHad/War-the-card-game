using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vojna
{
    internal class Kup
    {
        private List<Karta> karte;
        private Random r = new Random();

        public Kup()
        {
            karte = new List<Karta>();
        }

        public Kup(IEnumerable<Karta> začetek)
        {
            karte = new List<Karta>(začetek);
        }

        public int Count => karte.Count;

        public void Add(Karta k)
        {
            karte.Add(k);
        }

        public void Mešaj()
        {
            List<Karta> nove = new List<Karta>();
            while (karte.Count > 0)
            {
                int idx = r.Next(karte.Count);
                nove.Add(karte[idx]);
                karte.RemoveAt(idx);
            }
            karte = nove;
        }

        public Karta Deli()
        {
            if (karte.Count == 0) return null;
            Karta k = karte[0];
            karte.RemoveAt(0);
            return k;
        }

        public Karta Peek(int index)
        {
            if (index < 0 || index >= karte.Count) return null;
            return karte[index];
        }

        public void AddRange(IEnumerable<Karta> karte)
        {
            this.karte.AddRange(karte);
        }
    }
}
