using System;

public class Event
{
    public int EventId { get; }
    public string EventTitle { get; }
    public string EventDesc { get; }
    public DateTime StartsAt { get; }

    public Event(int eventId, string eventTitle, string eventDesc, DateTime startsAt)
    {
        EventId = eventId;
        EventTitle = eventTitle;
        EventDesc = eventDesc;
        StartsAt = startsAt;

       
    }
    public string GetDesc()
    {
        return $"{EventTitle}: {EventDesc}: - {StartsAt: yyyy-MM-dd HH:mm}";
    }
}
