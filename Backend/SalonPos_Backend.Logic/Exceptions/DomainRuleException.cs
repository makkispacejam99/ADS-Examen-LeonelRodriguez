namespace SalonPos_Backend.Logic.Exceptions;

public class DomainRuleException : Exception
{
    public DomainRuleException(string message) : base(message)
    {
    }
}