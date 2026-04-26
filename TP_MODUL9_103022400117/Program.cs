using System;

class Program
{
    static void Main(string[] args)
    {
        CovidConfig covidConfig = new CovidConfig();

        Console.WriteLine("--- PENGECEKAN PERTAMA ---");
        JalankanPengecekan(covidConfig);

        Console.WriteLine("\n--- MENGUBAH SATUAN SUHU ---");
        covidConfig.UbahSatuan();
        Console.WriteLine($"Satuan suhu berhasil diubah menjadi: {covidConfig.config.SatuanSuhu}");

        Console.WriteLine("\n--- PENGECEKAN KEDUA ---");
        JalankanPengecekan(covidConfig);

        Console.WriteLine("\nProgram selesai. Tekan tombol apa saja untuk keluar...");
        Console.ReadKey();
    }

    static void JalankanPengecekan(CovidConfig covidConfig)
    {
        Console.WriteLine($"Berapa suhu badan anda saat ini? Dalam nilai {covidConfig.config.SatuanSuhu}");
        double suhu = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam?");
        int hari = Convert.ToInt32(Console.ReadLine());

        bool suhuValid = false;

        if (covidConfig.config.SatuanSuhu == "celcius")
        {
            suhuValid = (suhu >= 36.5 && suhu <= 37.5);
        }
        else if (covidConfig.config.SatuanSuhu == "fahrenheit")
        {
            suhuValid = (suhu >= 97.7 && suhu <= 99.5);
        }

        bool hariValid = hari < covidConfig.config.BatasHariDemam;

        if (suhuValid && hariValid)
        {
            Console.WriteLine(covidConfig.config.PesanDiterima);
        }
        else
        {
            Console.WriteLine(covidConfig.config.PesanDitolak);
        }
    }
}