namespace NotificationApp.Models
{
    public class User
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";

        public override string ToString()
        {
            return $"Id: {Id} | Name: {Name} | Email: {Email} | Phone: {Phone}";
        }
    }
}