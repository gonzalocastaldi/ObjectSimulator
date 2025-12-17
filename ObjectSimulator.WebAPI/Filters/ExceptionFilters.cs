using Domain.CustomExceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ObjectSimulator.Filters;

public class ExceptionFilters : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var statusCode = 0;
        var respone = new ResponseDto
        {
            ExecutionSuccessful = false,
            Message = "Error interno del servidor"
        };
        if(context.Exception is InvalidAttributeException invalidAttributeException)
        {
            statusCode = 400;
            respone.Message = "Ocurrió un error de atributo: " + invalidAttributeException.Message;
        }

        if(context.Exception is InvalidClassException invalidClassException)
        {
            statusCode = 400;
            respone.Message = "Ocurrió un error de clase: " + invalidClassException.Message;
        }

        if(context.Exception is InvalidMethodException invalidMethodException)
        {
            statusCode = 400;
            respone.Message = "Ocurrió un error de método: " + invalidMethodException.Message;
        }

        if(context.Exception is InvalidMethodExecutionException invalidMethodExecutionException)
        {
            statusCode = 400;
            respone.Message = "Ocurrió un error en la ejecución del método: " + invalidMethodExecutionException.Message;
        }

        if(context.Exception is InvalidParameterException invalidParameterException)
        {
            statusCode = 400;
            respone.Message = "Ocurrió un error de parámetro: " + invalidParameterException.Message;
        }

        if(context.Exception is InvalidVariableException invalidVariableException)
        {
            statusCode = 400;
            respone.Message = "Ocurrió un error de variable: " + invalidVariableException.Message;
        }

        if(context.Exception is InvalidNamespaceException invalidNamespaceException)
        {
            statusCode = 400;
            respone.Message = "Ocurrió un error de namespace: " + invalidNamespaceException.Message;
        }

        if(context.Exception is ObjectNotFoundException objectNotFoundException)
        {
            statusCode = 404;
            respone.Message = "Objeto no encontrado:" + objectNotFoundException.Message;
        }

        if(context.Exception is RepeatedObjectException)
        {
            statusCode = 409;
            respone.Message = "El objeto ya existe";
        }

        if(context.Exception is UnknownAdapterException unknownAdapterException)
        {
            statusCode = 500;
            respone.Message = "Ocurrió un error de Adapter: " + unknownAdapterException.Message;
        }

        if(context.Exception is UnknownRepositoryException unknownRepositoryException)
        {
            statusCode = 500;
            respone.Message = "Ocurrió un error de Repositorio: " + unknownRepositoryException.Message;
        }

        if(context.Exception is UnknownServiceException unknownServiceException)
        {
            statusCode = 500;
            respone.Message = "Ocurrió un error de Servicio: " + unknownServiceException.Message;
        }

        if(context.Exception is ArgumentException argumentException)
        {
            statusCode = 400;
            respone.Message = "Argumento inválido: " + argumentException.Message;
        }

        if(context.Exception is ArgumentNullException argumentNullException)
        {
            statusCode = 400;
            respone.Message = "El argumento no puede ser nulo. " + argumentNullException.Message;
        }

        if(statusCode == 0)
        {
            statusCode = 500;
            respone.Message = "Ocurrió un error inesperado";
        }

        context.Result = new ObjectResult(respone)
        {
            StatusCode = statusCode
        };
    }
}
