using System;
using System.Collections.Generic;
using System.Text;

namespace Nutika_Hoone_Turvasüsteem
{
    class Inimene
    {
        public string Nimi { get; set; }
        public string Isikukood { get; set; }

        public Inimene(string nimi, string isikukood)
        {
            Nimi = nimi;
            Isikukood = isikukood;
        }

        public override string ToString()
        {
           return $"{Nimi} ({Isikukood})";
        }
    }
}
