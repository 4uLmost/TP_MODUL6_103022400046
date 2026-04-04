using System;
using System.Diagnostics;

public class SayaMusicTrack
{
    private int id;
    private string playCount;
    private string title;

    public SayaMusicTrack(string title)
    {
        Debug.Assert(title != null, "Error: Judul track tidak boleh null.");
        Debug.Assert(title.Length <= 100, "Error: Judul track maksimal 100 karakter.");

        this.title = title;
        this.playCount = "0";

        Random rnd = new Random();
        this.id = rnd.Next(10000, 100000);
    }

    public void IncreasePlayCount(int count)
    {
        Debug.Assert(count <= 10000000, "Error: Input penambahan play count maksimal 10.000.000 per pemanggilan.");
        try
        {
            checked
            {
                int currentPlayCount = int.Parse(this.playCount);
                currentPlayCount += count;
                this.playCount = currentPlayCount.ToString();
            }
        }
        catch (OverflowException)
        {
            Console.WriteLine("Exception ditangkap: Penambahan play count gagal karena melebihi batas maksimum integer");
        }
    }

    public void PrintTrackDetails()
    {
        Console.WriteLine("=== Track Details ===");
        Console.WriteLine("ID : " + this.id);
        Console.WriteLine("title : " + this.title);
        Console.WriteLine("playCount : " + this.playCount);
        Console.WriteLine("=====================");
    }
}

class Program
{
    static void Main(string[] args)
    {
        SayaMusicTrack track1 = new SayaMusicTrack("Lagu Kenangan");
        track1.PrintTrackDetails();

        track1.IncreasePlayCount(500000);
        track1.PrintTrackDetails();

        Console.WriteLine(">>> Memulai uji coba Overflow Exception...");

        for (int i = 0; i < 300; i++)
        {
            track1.IncreasePlayCount(10000000);
        }

        Console.WriteLine("\n>>> Detail lagu setelah terkena exception:");
        track1.PrintTrackDetails();
    }
}