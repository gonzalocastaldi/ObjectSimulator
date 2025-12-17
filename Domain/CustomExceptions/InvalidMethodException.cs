namespace Domain.CustomExceptions;

public class InvalidMethodException(string message) : Exception(message)
{
}
