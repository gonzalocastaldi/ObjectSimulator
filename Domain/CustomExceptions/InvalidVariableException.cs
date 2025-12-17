namespace Domain.CustomExceptions;

public class InvalidVariableException(string message) : Exception(message)
{
}
