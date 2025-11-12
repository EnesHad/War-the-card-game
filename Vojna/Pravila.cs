using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vojna
{
    internal class Pravila
    {
        public static void Pokazi()
        {
            string message = "PRAVILA IGRE VOJNA:\r\n\r\nIgralca dobita polovico kupa kart.\r\nOba hkrati pokažeta zgornjo karto.\r\nTisti z višjo karto zmaga rundo in dobi obe karti.\r\n\r\nČe sta karte enaki vrednosti, pride do vojne:\r\n  -Oba igralca pokažeta četrto karto iz kupa\r\n  -Zmagovalec dobi vse karte, ki so bile dane v rundi.\r\n\r\nDobljene karte se dajo na stranski kup. \r\nZmagovalec je tisti ki ima največ kart v stranskem kupu";

            MessageBox.Show(message, "Kako igrati", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
