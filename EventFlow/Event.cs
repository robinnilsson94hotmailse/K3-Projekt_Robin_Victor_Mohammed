using System;

namespace EventFlow
{
    public class Event
    {
        public string EventTitle { get; }
        public string EventDescription { get; }
        public DateTime StartsAt { get; }
        public Category EventCategory { get; }
        public Organizer EventOrganizer { get; }

        public Event(string eventTitle, string eventDescription, DateTime startsAt, Category eventCategory, Organizer eventOrganizer)
        {
            EventTitle = eventTitle;
            EventDescription = eventDescription;
            StartsAt = startsAt;
            EventCategory = eventCategory;
            EventOrganizer = eventOrganizer;
        }

        public string GetDesc()
        {
            return $"[{EventCategory.CategoryName}] {EventTitle}: " +
                $"\n    Description: {EventDescription} " +
                $"\n    Start time: {StartsAt:yyyy-MM-dd HH:mm}" +
                $"\n    Organizer: {EventOrganizer.OrganizerName}\n";
        }
    }
}