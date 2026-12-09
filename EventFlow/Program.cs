using System;
using System.Collections.Generic;

namespace EventFlow
{
    public class Program
    {
        static void Main(string[] args)
        {
            Category musicCategory = new Category(1, "Musik");
            Category sportsCategory = new Category(2, "Sport");

            Organizer malmoCultureHouse = new Organizer(1, "Malmö Kulturhus");
            Organizer malmoSportsOrganization = new Organizer(2, "Malmö Idrottsförening");

            List<Event> events = new List<Event>
            {
                new Event(1, "Livekonsert", "En kväll med livemusik", new DateTime(2027, 2, 20, 18, 0, 0), musicCategory, malmoCultureHouse, "Malmö"),
                new Event(2, "Fotbollsturnering", "En lokal fotbollsturnering", new DateTime(2027, 2, 21, 17, 0, 0), sportsCategory, malmoSportsOrganization, "Malmö")
            };

            Console.WriteLine("Evenemang: ");
            Console.WriteLine("-------------------------");

            foreach (Event eventItem in events)
            {
                Console.WriteLine(eventItem.GetDesc());
            }
        }
    }
}
