using Nutika_Hoone_Turvasüsteem;
using System.ComponentModel.DataAnnotations;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== NUTIKA HOONE TURVASÜSTEEM ===");
        var eraMajaUks = new Uks("punane", "maja123");
        var eraMaja = new EraMaja("Tamme tee 5, Tallinn", 120, eraMajaUks, laadija: true)
        {
            Klass = EnergiaKlass.A
        };

        var korterMajaUks = new Uks("hall", "korter123");
        var korterMaja = new KorteriteMaja("Pärnu mnt 42, Tallinn", 800, korterMajaUks, korteriteArv: 2)
        {
            Klass = EnergiaKlass.C
        };

        Console.WriteLine("--- Katse 1: InfoParing (uks lukus) ---");
        try
        {
            eraMaja.InfoParing();
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"[VIGA] {ex.Message}");
        }


        Console.WriteLine("--- Parooliga ukse avamine (EraMaja) ---");
        AvaUksParooliga(eraMaja.MajaUks, maxKatsed: 3);

        Console.WriteLine("--- Katse 2: InfoParing (uks avatud ---");
        try
        {
            eraMaja.InfoParing();
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"VIGA {ex.Message}");
        }
        Console.WriteLine("--- KorteriteMaja ukse avamine ---");
        AvaUksParooliga(korterMaja.MajaUks, maxKatsed: 3);

        try
        {
            korterMaja.InfoParing();
        }
        catch (UnauthorizedAccessException e)
        {
            Console.WriteLine($"VIGA {e}");
        }

        Console.WriteLine("--- Elanike lisamine KorteriteMajja ---");
        try
        {
            korterMaja.LisaElanik(new Inimene("Mari Mets", "49001010001"));
            korterMaja.LisaElanik(new Inimene("Jaan Kask", "11111111111"));

            korterMaja.LisaElanik(new Inimene("Liis Tamm", "232323219234"));
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine($"[VIGA] {e}");
        }

        eraMaja.LisaElanik(new Inimene("Peeter Kuusk", "38800000004"));

        Console.WriteLine("-- maja info ---");
        List<Hoone> hooned = new List<Hoone> { eraMaja, korterMaja };
        foreach (var hoone in hooned)
        {
            try
            {
                hoone.InfoParing();
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"VIGA {ex.Message}");
            }
        }
        Hoone.KuvaStatistika();
        Console.WriteLine("--- Andmete salvestamine faili ---");
        try
        {
            eraMaja.SalvestaAndmed();
            korterMaja.SalvestaAndmed();
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"[VIGA] {ex.Message}");
        }
    }
    static void AvaUksParooliga(Uks uks, int maxKatsed)
    {
        int katsed = 0;
        bool avatud = false;

        for (int i = 0; i < 3; i++)
        {
            Console.Write($"  Sisesta parool (katse {katsed + 1}/{maxKatsed}): ");
            string sisend = Console.ReadLine() ?? "";
            katsed++;

            try
            {
                uks.Ava(sisend);
                avatud = true;

                if (avatud = true)
                {
                    break;
                }


            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine($" Süsteem BLOKEERITUD!");
              
            }

           
        }
    }

} 

    
            