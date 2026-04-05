using System;

namespace TP_MODUL6_103022400022
{
    class Program
    {
        static void Main(string[] args)
        {
            SayaMusicTrack track = new SayaMusicTrack("Bohemian Rhapsody");
            track.PrintTrackDetails();
            track.IncreasePlayCount(5);
            track.PrintTrackDetails();
            track.IncreasePlayCount(10);
            track.PrintTrackDetails();
        }
    }
}