namespace Restaurants.Domain.Exceptions;

public class UnAuthenticatedException : Exception
{
    public UnAuthenticatedException() : base()
    {
    }

    public UnAuthenticatedException(string message) : base(message)
    {
    }

    public UnAuthenticatedException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
