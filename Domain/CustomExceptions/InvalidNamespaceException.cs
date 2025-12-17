namespace Domain.CustomExceptions;

public class InvalidNamespaceException(string message) : Exception(message)
{
}
