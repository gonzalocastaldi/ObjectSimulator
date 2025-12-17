using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;

namespace ServiceLogic;

public class ParameterService(IParameterRepository parameterRepository) : IParameterService
{
    private readonly IParameterRepository _parameterRepository = parameterRepository;

    public void CreateParameter(Parameter parameterToCreate)
    {
        if(parameterToCreate.Method == null)
        {
            throw new InvalidParameterException("The parameter must belong to a method.");
        }

        try
        {
            parameterToCreate.ParameterValidator();
            ValidateParameterInstance(parameterToCreate);
            _parameterRepository.Add(parameterToCreate);
        }
        catch(InvalidParameterException exceptionCaught)
        {
            throw new InvalidParameterException(exceptionCaught.Message);
        }
    }

    public List<Parameter> GetAllParameters()
    {
        try
        {
            return _parameterRepository.GetAllParameters();
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    public Parameter GetParameterById(Guid parameterId)
    {
        Parameter? parameterFound;
        try
        {
            parameterFound = _parameterRepository.GetParameterById(parameterId);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }

        if(parameterFound == null)
        {
            throw new ObjectNotFoundException($"El parámetro con el ID {parameterId} no existe.");
        }

        return parameterFound;
    }

    public List<Parameter> GetParametersOfAMethod(Guid methodId)
    {
        try
        {
            return _parameterRepository.GetParametersOfMethod(methodId);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    public void DeleteParameter(Parameter parameterToDelete)
    {
        try
        {
            _parameterRepository.DeleteParameter(parameterToDelete);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    public void UpdateParameter(Parameter parameterUpdated)
    {
        try
        {
            Parameter? parameterNotUpdated = _parameterRepository.GetParameterById(parameterUpdated.Id);

            parameterUpdated.ParameterValidator();

            _parameterRepository.UpdateParameter(parameterUpdated);
        }
        catch(InvalidParameterException exceptionCaught)
        {
            throw new InvalidParameterException(exceptionCaught.Message);
        }
        catch(RepeatedObjectException)
        {
            throw new RepeatedObjectException();
        }
        catch(Exception exceptionCaught)
        {
            throw new UnknownServiceException(exceptionCaught.Message);
        }
    }

    private void ValidateParameterInstance(Parameter parameter)
    {
        if(parameter.Instance != parameter.Type && parameter.Instance.ParentClass != parameter.Type)
        {
            throw new InvalidParameterException("The instance must be of the same type as the parameter or a parent class of the type.");
        }

        if(parameter.Instance.IsAbstract)
        {
            throw new InvalidParameterException("The instance cannot be abstract.");
        }
    }
}
