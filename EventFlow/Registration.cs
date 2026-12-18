using System;

namespace EventFlow
{
    public class Registration
    {
        public int RegistrationId { get; }
        public int EventId { get; }
        public string AttendeeName { get; }
        public string Email { get; }

        public Registration(int registrationId, int eventId, string attendeeName, string email)
        {
            RegistrationId = registrationId;
            EventId = eventId;
            AttendeeName = attendeeName;
            Email = email;
        }
    }
}