using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.Json;

public class DataMahasiswa_103022400022
{
    public string nama_depan { get; set; }
    public string nama_belakang { get; set; }
    public string nim { get; set; }
    public string fakultas { get; set; }

    public static void ReadJSON()
    {
        string path = "TP7_1_103022400022.json";
        string jsonString = File.ReadAllText(path);
        DataMahasiswa_103022400022 data = JsonSerializer.Deserialize<DataMahasiswa_103022400022>(jsonString);

        Console.WriteLine($"Nama {data.nama_depan} {data.nama_belakang} dengan nim {data.nim} dari fakultas {data.fakultas}");
    }
}