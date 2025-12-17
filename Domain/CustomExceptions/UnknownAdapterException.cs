namespace Domain.CustomExceptions;

public class UnknownAdapterException(string message) : Exception(message)
{
}
