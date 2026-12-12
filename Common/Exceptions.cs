namespace BookingWebAPi.Common
{
    // nem talalja a requestet
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }

    // utkozes requestben
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message)
        {
        }
    }

    // nemjo a szabaly
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message)
        {
        }
    }
}