namespace Domain.CustomExceptions;

public class InvalidApiKeyException(string message) : Exception(message)
{
}
