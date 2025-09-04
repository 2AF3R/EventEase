namespace EventEase.Data
{
    using System.Collections.Generic;

    public class AttendanceService
    {
        private readonly List<RegistrationModel> attendees = new();

        public void AddAttendee(RegistrationModel user)
        {
            attendees.Add(user);
        }

        public IReadOnlyList<RegistrationModel> GetAttendees() => attendees.AsReadOnly();
    }
}
