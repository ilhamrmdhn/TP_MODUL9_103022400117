using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

public class ConfigData
{
    [JsonPropertyName("satuan_suhu")]
    public string SatuanSuhu { get; set; }

    [JsonPropertyName("batas_hari_demam")]
    public int BatasHariDemam { get; set; }

    [JsonPropertyName("pesan_ditolak")]
    public string PesanDitolak { get; set; }

    [JsonPropertyName("pesan_diterima")]
    public string PesanDiterima { get; set; }

    public ConfigData() { }

    public ConfigData(string satuanSuhu, int batasHariDemam, string pesanDitolak, string pesanDiterima)
    {
        SatuanSuhu = satuanSuhu;
        BatasHariDemam = batasHariDemam;
        PesanDitolak = pesanDitolak;
        PesanDiterima = pesanDiterima;
    }
}

public class CovidConfig
{
    public ConfigData config;
    private const string filePath = "covid_config.json";

    public CovidConfig()
    {
        try
        {
            ReadConfigFile();
        }
        catch (Exception)
        {
            SetDefault();
            WriteNewConfigFile();
        }
    }

    private void ReadConfigFile()
    {
        string jsonString = File.ReadAllText(filePath);
        config = JsonSerializer.Deserialize<ConfigData>(jsonString);
    }

    private void SetDefault()
    {
        config = new ConfigData(
            "celcius",
            14,
            "Anda tidak diperbolehkan masuk ke dalam gedung ini",
            "Anda dipersilahkan untuk masuk ke dalam gedung ini"
        );
    }

    private void WriteNewConfigFile()
    {
        JsonSerializerOptions options = new JsonSerializerOptions()
        {
            WriteIndented = true
        };
        string jsonString = JsonSerializer.Serialize(config, options);
        File.WriteAllText(filePath, jsonString);
    }

    public void UbahSatuan()
    {
        if (config.SatuanSuhu == "celcius")
        {
            config.SatuanSuhu = "fahrenheit";
        }
        else if (config.SatuanSuhu == "fahrenheit")
        {
            config.SatuanSuhu = "celcius";
        }
        WriteNewConfigFile();
    }
}