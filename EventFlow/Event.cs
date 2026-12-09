using System;

namespace EventFlow
{
    public class Event
    {
        public string EventTitle { get; }
        public string EventDescription { get; }
        public DateTime StartsAt { get; }
        public Category EventCategory { get; }

        public Event(string eventTitle, string eventDescription, DateTime startsAt, Category eventCategory)
        {
            EventTitle = eventTitle;
            EventDescription = eventDescription;
            StartsAt = startsAt;
            EventCategory = eventCategory;

        }

        public string GetDesc()
        {
            return $"[{EventCategory.CategoryName}] {EventTitle}: \n{EventDescription} - {StartsAt:yyyy-MM-dd HH:mm}\n";
        }
    }
}