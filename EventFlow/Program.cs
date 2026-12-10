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
                new Event(2, "Fotbollsturnering", "En lokal fotbollsturnering", new DateTime(2027, 2, 21, 17, 0, 0), sportsCategory, malmoSportsOrganization, "Malmö"),
                new Event(1, "Filmkväll", "En kväll med livemusik", new DateTime(2027, 2, 20, 18, 0, 0), musicCategory, malmoCultureHouse, "Malmö")

            };
            
            Dictionary<int, Event> eventsById = new Dictionary<int, Event>();
            foreach (Event eventItem in events)
            {
                bool confirmAdd = eventsById.TryAdd(eventItem.EventId, eventItem);
                if (!confirmAdd)
                {
                    Console.WriteLine($"Följande evenemang kunde inte läggas till i Dictionary på grund av dublett Id: \n{eventItem.GetDesc()}");
                }
            }

            int Id = SearchEventById();
            if (!eventsById.ContainsKey(Id))
            {
                Console.WriteLine($"Det finns inget evenemang finns med Id \"{Id}\".");
            }
            else
            {
                Console.WriteLine(eventsById[Id]);
            }

            /*foreach(KeyValuePair<int, Event> eventById in eventsById)
            {
                Console.Write($"{eventById.Key}: ");
                Console.WriteLine(eventById.Value.ToString());
            }*/

            Console.WriteLine("Evenemang: ");
            Console.WriteLine("-------------------------");

            //foreach (Event eventItem in events)
            //{
            //    Console.WriteLine(eventItem.GetDesc());
            //}
        }

        static int SearchEventById()
        {
            while (true)
            {
                Console.Write("Vilket evenemang vill du hitta genom ID?: ");
                string Id = Console.ReadLine();

                if(!int.TryParse(Id, out int input))
                {
                    Console.WriteLine($"Input ska vara ett nummer! Försök igen");
                }
                else
                {
                    return input;
                }
            }  
        }
    }
}
