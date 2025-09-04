namespace EventEase.Data
{
    public class UserSessionService
    {
        public RegistrationModel CurrentUser { get; set; }
        public bool IsRegistered => CurrentUser != null;
    }
}
