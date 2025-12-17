namespace Domain.CustomExceptions;

public class InvalidInterfaceException(string message) : Exception(message)
{
}
