using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Vojna
{
    public partial class Form1 : Form
    {
        private Igralec igralec;
        private Igralec racunalnik;
        private Primerjava primerjalnik = new Primerjava();
        private Random r = new Random();
        int stevecRund = 0;
        public Form1()
        {
            InitializeComponent();
            HideAllBtn();
        }

        private void NovaIgra()
        {
            btnResetGame.Hide();
            btnNovaIgra.Hide();
            ShowAllBtn();
            btnIgraj.Text = "POKAŽI KARTO";
            // ustvarimo dek
            List<Karta> vseKarte = new List<Karta>();
            foreach (Karta.Znaki z in Enum.GetValues(typeof(Karta.Znaki)))
            {
                for (int v = 1; v <= 13; v++)
                    vseKarte.Add(new Karta(z, v));
            }

            Kup kup = new Kup(vseKarte);
            kup.Mešaj();
            // Ustvarimo Igralce
            igralec = new Igralec("Igralec", r);
            racunalnik = new Igralec("Računalnik", r);

            // razdeli karte 26/26
            for (int i = 0; i < 52; i++)
            {
                if (i % 2 == 0)
                    igralec.VzemiKarto(kup.Deli());
                else
                    racunalnik.VzemiKarto(kup.Deli());
            }

            lstLog.Items.Clear();
            lstLog.Items.Add("Nova igra! Karte razdeljene.");

            PosodobiStevce();

            // Glavni kupi na ozadje
            pbIgralec.Image = Properties.Resources.ozadje;
            pbRacunalnik.Image = Properties.Resources.ozadje;

            // Stranski kupi na ozadje
            pbIgralecStranskiKup.Image = Properties.Resources.ozadje;
            pbRacunalnikStranskiKup.Image = Properties.Resources.ozadje;

            pbIgralecStranskiKup.Hide();
            pbRacunalnikStranskiKup.Hide();
            lblIgralecStranski.Hide();
            lblRacunalnikStranski.Hide();

            btnIgraj.Enabled = true;
        }

        private void btnNovaIgra_Click(object sender, EventArgs e)
        {
            NovaIgra();
        }

        private void btnIgraj_Click(object sender, EventArgs e)
        {
            if (stevecRund > 0)
            {
                pbIgralecStranskiKup.Show();
                pbRacunalnikStranskiKup.Show();
                lblIgralecStranski.Show();
                lblRacunalnikStranski.Show();
                btnIgraj.Text = "NASLEDNJA KARTA";
            }

            lstLog.Items.Insert(0, "");
            // vzemi zgornjo karto iz glavnega kupa
            Karta kartaIgralec = igralec.DajZgornjoKarto();
            Karta kartaRacunalnik = racunalnik.DajZgornjoKarto();

            if (kartaIgralec == null || kartaRacunalnik == null)
            {
                KonecIgre();
                return;
            }

            // pokaži trenutne karte
            pbIgralec.Image = kartaIgralec.Slika;
            pbRacunalnik.Image = kartaRacunalnik.Slika;

            lstLog.Items.Insert(0, $"{igralec.Ime}: {kartaIgralec.Ime} | {racunalnik.Ime}: {kartaRacunalnik.Ime}");

            List<Karta> runda = new List<Karta> { kartaIgralec, kartaRacunalnik };

            //primerjamo karte in dobimo razultat kdo je zmagal 
            int rez = primerjalnik.Compare(kartaIgralec, kartaRacunalnik);

            if (rez > 0)
            {
                igralec.DodajNaStranskiKup(runda);
                lstLog.Items.Insert(0, "✨ Igralec zmaga rundo! ✨");
            }
            else if (rez < 0)
            {
                racunalnik.DodajNaStranskiKup(runda);
                lstLog.Items.Insert(0, "💀 Računalnik zmaga rundo! 💀");
            }
            else
            {
                lstLog.Items.Insert(0, "Izenačeno — VOJNA!");
                Vojna(runda);
            }

            PosodobiStevce();


            // preveri konec igre
            if (igralec.ŠtevecKart == 0 && racunalnik.ŠtevecKart == 0)
            {
                KonecIgre();
            }
        }

        private void Vojna(List<Karta> trenutniKup)
        {
            //kup kart za stranski dek
            List<Karta> dodatne = new List<Karta>();

            //izenaceno
            for (int i = 0; i < 3; i++)
            {
                var p = igralec.DajZgornjoKarto();
                var c = racunalnik.DajZgornjoKarto();
                if (p != null) dodatne.Add(p);
                if (c != null) dodatne.Add(c);
            }

            //za primerjavo kart
            var pOdlocilna = igralec.DajZgornjoKarto();
            var cOdlocilna = racunalnik.DajZgornjoKarto();
            if (pOdlocilna != null) dodatne.Add(pOdlocilna);
            if (cOdlocilna != null) dodatne.Add(cOdlocilna);

            //ce zmanka kart koncaj igro
            if (pOdlocilna == null || cOdlocilna == null)
            {
                KonecIgre();
                return;
            }

            pbIgralec.Image = pOdlocilna.Slika;
            pbRacunalnik.Image = cOdlocilna.Slika;
            lstLog.Items.Insert(0, "");
            lstLog.Items.Insert(0, $"VOJNA: {pOdlocilna.Ime} proti {cOdlocilna.Ime}");

            //primerjamo karte in dobimo razultat kdo je zmagal 
            int rez = primerjalnik.Compare(pOdlocilna, cOdlocilna);


            if (rez > 0)
            {
                //igralec je zmagal vojno
                igralec.DodajNaStranskiKup(trenutniKup);
                igralec.DodajNaStranskiKup(dodatne);
                lstLog.Items.Insert(0, "✨ Igralec zmaga vojno! ✨");
            }
            else if (rez < 0)
            {
                //racunalnik je zmagal vojno
                racunalnik.DodajNaStranskiKup(trenutniKup);
                racunalnik.DodajNaStranskiKup(dodatne);
                lstLog.Items.Insert(0, "💀 Računalnik zmaga vojno! 💀");
            }
            else
            {
                lstLog.Items.Insert(0, "Nova vojna!");
                trenutniKup.AddRange(dodatne);
                Vojna(trenutniKup);
            }
        }

        private void PosodobiStevce()
        {   //posodabljanje stevcev koliko kart imata se igralca in koliko kart sta dobila
            //lbl za igralca
            lblSteviloIgralec.Text = igralec.ŠtevecKart.ToString();
            lblIgralecStranski.Text = igralec.ŠtevecKartStranski.ToString();


            //lbl za racunalnik
            lblRacunalnikStranski.Text = racunalnik.ŠtevecKartStranski.ToString();
            lblSteviloRacunalnik.Text = racunalnik.ŠtevecKart.ToString();
            stevecRund++;
        }

        private void KonecIgre()
        {
            btnIgraj.Enabled = false;
            //dobimo zmagovalca
            string zmagovalec;
            if (igralec.ŠteviloZmaganihKart > racunalnik.ŠteviloZmaganihKart)
                zmagovalec = "✨ IGRALEC ✨";
            else if (racunalnik.ŠteviloZmaganihKart > igralec.ŠteviloZmaganihKart)
                zmagovalec = "💀 RAČUNALNIK 💀";
            else
                zmagovalec = "? Neodločeno ?";

            // pokazi v listBox kdo je zmagal
            lstLog.Items.Clear();
            lstLog.Items.Insert(0, "Igro je zmagal " + zmagovalec);


            btnResetGame.Show();

        }

        private void btnResetGame_Click(object sender, EventArgs e)
        {
            NovaIgra();
        }


        public void HideAllBtn()
        {
            //skrijemo vse gumbe
            btnIgraj.Hide();
            lblSteviloIgralec.Hide();
            lblSteviloRacunalnik.Hide();
            lblRacunalnikStranski.Hide();
            lblIgralecStranski.Hide();
            btnResetGame.Hide();
            btnPravila.Hide();

        }

        public void ShowAllBtn()
        {
            //pokazemo vse gumbe
            btnIgraj.Show();
            lblSteviloIgralec.Show();
            lblSteviloRacunalnik.Show();
            lblRacunalnikStranski.Show();
            lblIgralecStranski.Show();
            lstLog.Show();
            btnPravila.Show();
        }

        private void btnPravila_Click(object sender, EventArgs e)
        {
            Pravila.Pokazi();
        }
    }
}