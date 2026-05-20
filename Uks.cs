using System;
using System.Collections.Generic;
using System.Text;

namespace Nutika_Hoone_Turvasüsteem
{
    class Uks : ILukustatav
    {
        private bool _onLukus = true;
        private readonly string _parool;

        public string Varv { get; set; }
        public bool OnLukus => _onLukus;

      
        public Uks(string varv, string parool)
        {
            Varv = varv;
            _parool = parool;
        }

        public void Lukusta()
        {
            _onLukus = true;
            Console.WriteLine($"UKS {Varv} uks on LUKUS.");
        }

       
        public void Ava(string parool)
        {

            if (parool != _parool)
            {
                  throw new UnauthorizedAccessException ("Süsteem BLOKEERITUD! Liiga palju valesid katseid.");
            }
            _onLukus = false;
            Console.WriteLine($"UKS {Varv} uks on avatud.");
        }
    }
}
