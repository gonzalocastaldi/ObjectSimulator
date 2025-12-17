namespace Domain.CustomExceptions;

public class UnknownRepositoryException(string message) : Exception(message)
{
}
