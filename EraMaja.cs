using System;
using System.Collections.Generic;
using System.Text;

namespace Nutika_Hoone_Turvasüsteem
{
    class EraMaja : Hoone
    {
        public bool OnElektriautoLaadija { get; set; }

        public EraMaja(string aadress, int pindala, Uks uks, bool laadija = false)
            : base(aadress, pindala, uks)
        {
            OnElektriautoLaadija = laadija;
        }

        public override double ArvutaYlalpidamiskulu()
        {
            double baas = Pindala * 12.5;
            if (OnElektriautoLaadija) baas += 600;
            return baas * EnergiaKoefitsient();
        }
    }
}
