using System;

namespace Restaurants.Domain.Exceptions;

public class UniqueException : Exception
{
    public UniqueException() : base()
    {
    }

    public UniqueException(string message) : base(message)
    {
    }
}