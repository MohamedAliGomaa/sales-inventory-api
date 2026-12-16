namespace SalesInventory.Application.Common.Exceptions;

/// <summary>
/// Thrown when the request is understood but breaks a business rule
/// (for example: selling more units than the stock has). The API turns it into HTTP 400.
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
