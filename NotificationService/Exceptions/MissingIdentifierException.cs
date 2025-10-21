namespace NotificationService.Exceptions
{
    public class MissingIdentifierException : Exception
    {
        public MissingIdentifierException() { }
        public MissingIdentifierException(string message) : base(message) {}
    }
}
