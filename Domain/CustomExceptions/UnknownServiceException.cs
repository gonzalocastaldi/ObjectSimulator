namespace Domain.CustomExceptions;

public class UnknownServiceException(string message) : Exception(message)
{
}
