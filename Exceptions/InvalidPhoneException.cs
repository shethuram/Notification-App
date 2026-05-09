namespace NotificationApp.Exceptions
{
    public class InvalidPhoneException : Exception
    {
        public InvalidPhoneException()
            : base("Invalid phone number")
        {
        }
    }
}