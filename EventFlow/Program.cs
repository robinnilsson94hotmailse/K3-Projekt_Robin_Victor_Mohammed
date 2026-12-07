using System;
using System.Collections.Generic;

namespace EventFlow
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<Event> events = new List<Event>
            {
                new Event("Livekonsert", "En kväll med livemusik", new DateTime(2027, 2, 20, 18, 0, 0)),
                new Event("Fotbollsturnering", "En lokal fotbollsturnering", new DateTime(2027, 2, 21, 17, 0, 0))
            };

            Console.WriteLine("Träningspass: ");

            foreach (Event eventItem in events)
            {
                Console.WriteLine(eventItem.GetDesc());
            }
        }
    }
}