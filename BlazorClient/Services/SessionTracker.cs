using System.Reflection.Metadata.Ecma335;

namespace BlazorClient.Services
{
    public class SessionTracker
    {
        private string _sessionId = string.Empty;

        public SessionTracker()
        {
            if (string.IsNullOrWhiteSpace(_sessionId))
            {
                _sessionId = Guid.NewGuid().ToString();
            }
        }

        public string GetSessionId() => _sessionId;
    }
}
