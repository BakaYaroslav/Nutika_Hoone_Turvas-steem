using System;
using System.Collections.Generic;
using System.Text;

namespace Nutika_Hoone_Turvasüsteem
{
    class KorteriteMaja : Hoone
    {
        public int KorteriteArv { get; set; }

        public KorteriteMaja(string aadress, int pindala, Uks uks, int korteriteArv)
            : base(aadress, pindala, uks)
        {
            KorteriteArv = korteriteArv;
        }

        public override double ArvutaYlalpidamiskulu()
        {
            double baas = (Pindala * 8.0) + (KorteriteArv * 150);
            return baas * EnergiaKoefitsient();
        }
        public override void LisaElanik(Inimene isik)
        {
            if (Elanikud.Count >= KorteriteArv)
            {

                Console.WriteLine($"Kõik korterid on hõivatud! ({KorteriteArv}/{KorteriteArv})");
            }
            base.LisaElanik(isik);
        }
    }

}
