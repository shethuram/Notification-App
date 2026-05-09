namespace NotificationApp.Exceptions
{
    public class InvalidEmailException : Exception
    {
        public InvalidEmailException()
            : base("Invalid email format")
        {
        }
    }
}