namespace Domain.CustomExceptions;

public class InvalidClassException(string message) : Exception(message)
{
}
