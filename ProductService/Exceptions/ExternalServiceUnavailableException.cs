namespace ProductService.Exceptions
{
    public class ExternalServiceUnavailableException : Exception
    {
        public ExternalServiceUnavailableException(string serviceName, Exception? innerException = null)
            : base($"{serviceName} is currently unavailable or failed to respond correctly.", innerException)
        {
        }
    }

}
