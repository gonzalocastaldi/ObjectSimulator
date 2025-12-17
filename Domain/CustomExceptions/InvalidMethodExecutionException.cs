namespace Domain.CustomExceptions;

public class InvalidMethodExecutionException(string message) : Exception(message)
{
}
