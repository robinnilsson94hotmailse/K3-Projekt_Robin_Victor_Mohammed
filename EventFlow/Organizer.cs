using System;

namespace EventFlow
{
    public class Organizer
    {
        public int OrganizerId { get; }
        public string OrganizerName { get; }

        public Organizer(int organizerId, string organizerName)
        {
            OrganizerId = organizerId;
            OrganizerName = organizerName;
        }
    }
}