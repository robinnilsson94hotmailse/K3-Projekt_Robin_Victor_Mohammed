using System;

namespace EventFlow
{
    public class Event
    {
        public int EventId { get; }
        public string EventTitle { get; }
        public string EventDescription { get; }
        public DateTime StartsAt { get; }
        public Category EventCategory { get; }
        public Organizer EventOrganizer { get; }
        public string EventLocation { get; }

        public Event(int eventId, string eventTitle, string eventDescription, DateTime startsAt, Category eventCategory, Organizer eventOrganizer, string eventLocation)
        {
            EventId = eventId;
            EventTitle = eventTitle;
            EventDescription = eventDescription;
            StartsAt = startsAt;
            EventCategory = eventCategory;
            EventOrganizer = eventOrganizer;
            EventLocation = eventLocation;
        }

        public string GetDesc()
        {
            return $"[{EventCategory.CategoryName}] {EventId}: {EventTitle}: " +
                $"\n    Description: {EventDescription} " +
                $"\n    Start time: {StartsAt:yyyy-MM-dd HH:mm}" +
                $"\n    Category: {EventCategory.CategoryName}" +
                $"\n    Organizer: {EventOrganizer.OrganizerName}" +
                $"\n    Location: {EventLocation}\n";
        }

        public override string ToString()
        {
            return GetDesc();
        }
    }
}