namespace Domain.CustomExceptions;

public class InvalidParameterException(string message) : Exception(message)
{
}
