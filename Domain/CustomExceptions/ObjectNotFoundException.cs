namespace Domain.CustomExceptions;

public class ObjectNotFoundException(string message) : Exception(message)
{
}
