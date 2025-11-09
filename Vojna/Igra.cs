using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Vojna
{
    internal class Igra
    {
        public Igralec igralec;
        public Igralec nasprotnik;

        private Kup talon;
        private List<Karta> sideDeck; // za tie
        private Random r = new Random();

        public Igra(string imeIgralca, string imeNasprotnika)
        {
            igralec = new Igralec(imeIgralca, r);
            nasprotnik = new Igralec(imeNasprotnika, r);
            talon = new Kup();
            sideDeck = new List<Karta>();
            PripraviKarte();
        }

        private void PripraviKarte()
        {
            // ustvari vse karte
            foreach (Karta.Znaki z in Enum.GetValues(typeof(Karta.Znaki)))
            {
                for (int v = 1; v <= 13; v++)
                    talon.Add(new Karta(z, v));
            }

            talon.Mešaj();

            // deli po 26 kart vsakemu
            for (int i = 0; i < 26; i++)
            {
                igralec.VzemiKarto(talon.Deli());
                nasprotnik.VzemiKarto(talon.Deli());
            }
        }

        /// <summary>
        /// Odigra eno rundo. Vrne karte in rezultat:
        /// 0 = tie, 1 = igralec zmaga, 2 = nasprotnik zmaga
        /// </summary>
        public (Karta, Karta, int) IgrajKrog()
        {
            if (igralec.ŠtevecKart == 0 || nasprotnik.ŠtevecKart == 0)
                return (null, null, 0);

            Karta kartaIgralec = igralec.DajZgornjoKarto();
            Karta kartaNasprotnik = nasprotnik.DajZgornjoKarto();

            // dodamo v sideDeck
            sideDeck.Add(kartaIgralec);
            sideDeck.Add(kartaNasprotnik);

            int zmagovalec = 0;

            if (kartaIgralec.Vrednost > kartaNasprotnik.Vrednost)
            {
                // igralec pobere vse karte iz sideDeck
                igralec.DodajKarteNaDno(sideDeck);
                sideDeck.Clear();
                zmagovalec = 1;
            }
            else if (kartaNasprotnik.Vrednost > kartaIgralec.Vrednost)
            {
                // nasprotnik pobere vse karte iz sideDeck
                nasprotnik.DodajKarteNaDno(sideDeck);
                sideDeck.Clear();
                zmagovalec = 2;
            }
            // če je enako, zmagovalec ostane 0 -> tie, sideDeck se ohrani

            return (kartaIgralec, kartaNasprotnik, zmagovalec);
        }

        /// <summary>
        /// Preveri konec igre
        /// -1 = nasprotnik zmaga
        /// 1 = igralec zmaga
        /// 0 = igra še poteka
        /// </summary>
        public int PreveriKonec()
        {
            if (igralec.ŠtevecKart == 0) return -1;
            if (nasprotnik.ŠtevecKart == 0) return 1;
            return 0;
        }

        public int SteviloKartIgralca() => igralec.ŠtevecKart;
        public int SteviloKartNasprotnika() => nasprotnik.ŠtevecKart;
        public List<Karta> SideDeck => sideDeck; // da UI lahko pokaže playerSideDeck / opponentSideDeck
    }
}