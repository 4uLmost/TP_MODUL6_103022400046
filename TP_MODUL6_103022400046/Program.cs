using System;

public class SayaMusicTrack
{
    private int id;
    private string playCount;
    private string title;

    public SayaMusicTrack(string title)
    {
        this.title = title;
        this.playCount = "0";

        Random rnd = new Random();
        this.id = rnd.Next(10000, 100000);
    }

    public void IncreasePlayCount(int count)
    {
        int currentPlayCount = int.Parse(this.playCount);
        currentPlayCount += count;
        this.playCount = currentPlayCount.ToString();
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
    }
}