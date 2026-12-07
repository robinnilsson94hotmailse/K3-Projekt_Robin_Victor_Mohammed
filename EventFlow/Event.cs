using System;

namespace EventFlow
{
    public class Event
    {
        public string EventTitle { get; }
        public string EventDesc { get; }
        public DateTime StartsAt { get; }

        public Event(string eventTitle, string eventDesc, DateTime startsAt)
        {
            EventTitle = eventTitle;
            EventDesc = eventDesc;
            StartsAt = startsAt;
        }

        public string GetDesc()
        {
            return $"{EventTitle}: {EventDesc} - {StartsAt:yyyy-MM-dd HH:mm}";
        }
    }
}