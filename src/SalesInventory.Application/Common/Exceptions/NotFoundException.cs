namespace SalesInventory.Application.Common.Exceptions;

/// <summary>Thrown when something the caller asked for does not exist. The API turns it into HTTP 404.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
