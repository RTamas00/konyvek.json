using System.Text.Json;

namespace konyvek.json
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string file = File.ReadAllText(@"C:\Users\radvanyit\source\repos\konyvek.json\konyvek.json");
                Gyoker gy = JsonSerializer.Deserialize<Gyoker>(file);

              
                Console.WriteLine("Ifjúsági regények:");
                foreach (var k in gy.konyvek)
                {
                    if (k.mufaj.ToLower().Contains("ifjúsági"))
                        Console.WriteLine(k);
                }

              
                for (int i = 0; i < gy.konyvek.Count - 1; i++)
                {
                    for (int j = i + 1; j < gy.konyvek.Count; j++)
                    {
                        if (gy.konyvek[i].ar > gy.konyvek[j].ar)
                        {
                            Konyv temp = gy.konyvek[i];
                            gy.konyvek[i] = gy.konyvek[j];
                            gy.konyvek[j] = temp;
                        }
                    }
                }

                Console.WriteLine("\nÁr szerint rendezve:");
                foreach (var k in gy.konyvek)
                {
                    Console.WriteLine(k);
                }

                Console.WriteLine("\nCsoportosítás oldalszám szerint:");

                foreach (var k in gy.konyvek)
                {
                    int kategoria = (k.oldalszam / 100) * 100;
                    Console.WriteLine($"{k.nev} -> {kategoria}-{kategoria + 99} oldal");
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine("JSON feldolgozási hiba: " + ex.Message);
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("Fájlkezelési hiba: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba: " + ex.Message);
            }
        }
    }
}
