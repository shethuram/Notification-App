namespace NotificationApp.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        public string Phone { get; set; } = "";

        // Navigation Property
        public List<Notification> Notifications
            { get; set; } = new();

        public override string ToString()
        {
            return
                $"User Id : {Id}\n" +
                $"Name    : {Name}\n" +
                $"Email   : {Email}\n" +
                $"Phone   : {Phone}";
        }
    }
}