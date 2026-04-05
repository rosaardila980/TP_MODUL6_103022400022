using System;
using System.Collections.Generic;
using System.Text;

namespace TP_MODUL6_103022400022
{
    class SayaMusicTrack
    {
        // Attributes
        private int id;
        private string playCount;
        private string title;

        // Constructor
        public SayaMusicTrack(string title)
        {
            this.title = title;
            this.id = new Random().Next(10000, 99999); // 5 digit random
            this.playCount = "0";
        }

        // Method 1: IncreasePlayCount
        public void IncreasePlayCount(int count)
        {
            int current = int.Parse(playCount);
            current += count;
            playCount = current.ToString();
        }

        // Method 2: PrintTrackDetails
        public void PrintTrackDetails()
        {
            Console.WriteLine($"ID: {id} | Title: {title} | Play Count: {playCount}");
        }
    }
}