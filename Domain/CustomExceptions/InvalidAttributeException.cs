namespace Domain.CustomExceptions;

public class InvalidAttributeException(string message) : Exception(message)
{
}
