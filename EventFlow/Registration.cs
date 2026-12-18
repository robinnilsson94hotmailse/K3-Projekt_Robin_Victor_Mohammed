using System;

namespace EventFlow
{
    public class Registration
    {
        public int RegistrationId { get; set; }
        public int EventId { get; set; }
        public string AttendeeName { get; set; }
        public string Email { get; set; }

        public Registration(int registrationId, int eventId, string attendeeName, string email)
        {
            RegistrationId = registrationId;
            EventId = eventId;
            AttendeeName = attendeeName;
            Email = email;
        }
    }
}