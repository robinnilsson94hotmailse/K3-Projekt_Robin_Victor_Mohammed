using System;
using System.Collections.Generic;

namespace EventFlow
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Instantiate objects for class "Category" and "Organizer"
            Category musicCategory = new Category(1, "Musik");
            Category sportsCategory = new Category(2, "Sport");
            Category cultureCategory = new Category(3, "Kultur");
            Category familyCategory = new Category(4, "Familj");
            Category adventureCategory = new Category(5, "Äventyr");

            Organizer malmoCultureHouse = new Organizer(1, "Malmö Kulturhus");
            Organizer malmoSportsOrganization = new Organizer(2, "Malmö Idrottsförening");
            Organizer eventMalmo = new Organizer(3, "Event Malmö");


            //Ordered List for creating objects through instantiation, using class and type "Event"
            List<Event> events = new List<Event>
            {
                new Event(1, "Livekonsert", "En kväll med livemusik.", new DateTime(2027, 2, 20, 18, 0, 0), musicCategory, malmoCultureHouse, "Malmö Kulturhus"),
                new Event(2, "Fotbollsturnering", "En lokal fotbollsturnering.", new DateTime(2027, 2, 21, 17, 0, 0), sportsCategory, malmoSportsOrganization, "Malmö Idottsplats"),
                new Event(3, "Konstutställning", "En utställning med lokal konst.", new DateTime(2027, 2, 25, 17, 0, 0), cultureCategory, malmoCultureHouse, "Galleri Malmö"),
                new Event(4, "Familjedag", "Aktiviteter för hela familjen.", new DateTime(2027, 3, 1, 15, 0, 0), familyCategory, eventMalmo, "Folkets Park"),
                new Event(5, "Movie Night", "En sen natt där besökare kollar på en film.", new DateTime(2027, 4, 4, 18, 0, 0), cultureCategory, malmoCultureHouse, "Malmö Filmfestival")
            };
            
            //Dictionary to copy objects from List "events" and assigns unique values for event objects, excludes objects with duplicate IDs
            Dictionary<int, Event> eventsById = new Dictionary<int, Event>();
            foreach (Event eventItem in events)
            {
                bool confirmAdd = eventsById.TryAdd(eventItem.EventId, eventItem);
                if (!confirmAdd)
                {
                    Console.WriteLine($"Följande evenemang kunde inte läggas till i Dictionary på grund av dublett Id: \n{eventItem.GetDesc()}");
                }
            }

            //Prints out Event list, using List "events"
            Console.WriteLine("Evenemang: ");
            Console.WriteLine("-------------------------");

            foreach (Event eventItem in events)
            {
                Console.WriteLine(eventItem.GetDesc());
            }

            //Search method is called to browse through Dictionary "eventsById", based on user input
            int SearchId = SearchEventById();
            if (eventsById.TryGetValue(SearchId, out Event foundEvent))
            {
                Console.WriteLine(foundEvent);
            }
            else
            {
                Console.WriteLine($"Det finns inget evenemang med Id \"{SearchId}\".");
            }

            // Groups events by category and counts how many events each category contains.
            var eventsByCategory = events.GroupBy(eventItem => eventItem.EventCategory.CategoryName);
            var eventsByCategory = events.GroupBy(eventItem => eventItem.EventCategory.CategoryName);
            Console.WriteLine("Antal evenemang per kategori: ");
            Console.WriteLine("-------------------------");
            foreach (var group in eventsByCategory)
            {
                Console.WriteLine($"{group.Key}: {group.Count()}");
            }
            Console.WriteLine();

            Console.Write("Vilken kategori vill du söka på?: ");
            string categoryInput = (Console.ReadLine() ?? "").Trim();

            // Filters events by category, sorts them by start date and selects their descriptions.
            List<string> categoryResult = events
                .Where(eventItem => eventItem.EventCategory.CategoryName.Equals(categoryInput, StringComparison.OrdinalIgnoreCase))
                .OrderBy(eventItem => eventItem.StartsAt)
                .Select(eventItem => eventItem.GetDesc())
                .ToList();

            Console.WriteLine($"Evenemang i kategorin {categoryInput}: ");
            Console.WriteLine("-------------------------");
            if (categoryResult.Count == 0)
            {
                Console.WriteLine($"Inga evenemang hittades i kategorin \"{categoryInput}\".");
            }
            else
            {
                foreach (string line in categoryResult)
                {
                    Console.WriteLine(line);
                }
            }
            Console.WriteLine();
        }

        //Method called for user input, searches through events with ID, includes exception-handling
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
