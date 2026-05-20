using System;
using System.Collections.Generic;
using System.Text;

namespace Nutika_Hoone_Turvasüsteem
{
    abstract class Hoone
    {
        public string Aadress { get; set; }
        public int Pindala { get; set; }
        public Uks MajaUks { get; set; }

        public List<Inimene> Elanikud { get; set; } = new List<Inimene>();


        public EnergiaKlass Klass { get; set; } = EnergiaKlass.C;

        public static int ParinguteArv { get; set; } = 0;

        protected Hoone(string aadress, int pindala, Uks uks)
        {
            Aadress = aadress;
            Pindala = pindala;
            MajaUks = uks;
        }

        public void InfoParing()
        {
            if (MajaUks.OnLukus)
            {

                Console.WriteLine($"Hoone '{Aadress}' uks on lukus! Juurdepääs keelatud."); 
            }

            double kulu = ArvutaYlalpidamiskulu();
            Console.WriteLine($"--- HOONE INFO ---");
            Console.WriteLine($" Aadress:{Aadress}");
            Console.WriteLine($" Pindala:{Pindala} m²");
            Console.WriteLine($" Energiaklass:{Klass}");
            Console.WriteLine($" Ülalpidamiskulu:{kulu:F2} €");

          
            if (Elanikud.Count > 0)
            {
                Console.WriteLine($"  Elanikud ({Elanikud.Count}):");
                foreach (var e in Elanikud)
                    Console.WriteLine($" - {e}");
            }
            Console.WriteLine("------------------");
            ParinguteArv++;
        }

      
        public static void KuvaStatistika()
        {
            Console.WriteLine($"STATISTIKA: Süsteemist on hoonete andmeid vaadatud: {ParinguteArv} korda.");
        }

        
        public virtual void LisaElanik(Inimene isik)
        {
            Elanikud.Add(isik);
            Console.WriteLine($"ELANIK: {isik.Nimi} lisati majja: {Aadress}");
        }

        
        public abstract double ArvutaYlalpidamiskulu();

      
        protected double EnergiaKoefitsient()
        {
            return Klass switch
            {
                EnergiaKlass.A => 0.8,
                EnergiaKlass.B => 0.9,
                EnergiaKlass.C => 1.0,
                EnergiaKlass.D => 1.2,
                EnergiaKlass.E => 1.5,
                _ => 1.0
            };
        }

        
        public void SalvestaAndmed()
        {
            if (MajaUks.OnLukus)
            {
                Console.WriteLine("Faili kirjutamine keelatud – uks on lukus!");
            }

            string rida = $"{Aadress} | {Pindala} m² | Klass: {Klass} | Kulu: {ArvutaYlalpidamiskulu():F2} €";
            File.AppendAllText("hooned.txt", rida + Environment.NewLine);
            Console.WriteLine($"[FAIL] Hoone andmed salvestati faili 'hooned.txt'.");
        }
    }
}