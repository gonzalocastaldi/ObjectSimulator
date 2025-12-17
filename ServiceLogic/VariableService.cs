using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;

namespace ServiceLogic;

public class VariableService(IVariableRepository variableRepository) : IVariableService
{
    private readonly IVariableRepository _variableRepository = variableRepository;

    public void CreateVariable(Variable variableToCreate)
    {
        if(variableToCreate.Method == null)
        {
            throw new InvalidVariableException("The variable must belong to a method.");
        }

        try
        {
            variableToCreate.VariableValidator();
            ValidateVariableInstance(variableToCreate);
            _variableRepository.Add(variableToCreate);
        }
        catch(InvalidVariableException exceptionCaught)
        {
            throw new InvalidVariableException(exceptionCaught.Message);
        }
    }

    public List<Variable> GetAllVariables()
    {
        try
        {
            return _variableRepository.GetAllVariables();
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    public Variable GetVariableById(Guid variableId)
    {
        Variable? variableFound;
        try
        {
            variableFound = _variableRepository.GetVariableById(variableId);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }

        if(variableFound == null)
        {
            throw new ObjectNotFoundException($"La variable con el ID {variableId} no existe.");
        }

        return variableFound;
    }

    public List<Variable> GetVariablesOfAMethod(Guid methodId)
    {
        try
        {
            return _variableRepository.GetVariablesOfMethod(methodId);
        }
        catch(Exception exception)
        {
            throw new UnknownServiceException(exception.Message);
        }
    }

    public void DeleteVariable(Variable variableToDelete)
    {
        try
        {
            _variableRepository.DeleteVariable(variableToDelete);
        }
        catch(InvalidVariableException exceptionCaught)
        {
            throw new InvalidVariableException(exceptionCaught.Message);
        }
    }

    public void UpdateVariable(Variable variableUpdated)
    {
        try
        {
            Variable? variableNotUpdated = _variableRepository.GetVariableById(variableUpdated.Id);

            variableUpdated.VariableValidator();

            _variableRepository.UpdateVariable(variableUpdated);
        }
        catch(InvalidVariableException exceptionCaught)
        {
            throw new InvalidVariableException(exceptionCaught.Message);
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

    private void ValidateVariableInstance(Variable variable)
    {
        if(variable.Instance != variable.Type && variable.Instance.ParentClass != variable.Type)
        {
            throw new InvalidAttributeException("The instance must be of the same type as the variable or a parent class of the type.");
        }

        if(variable.Instance.IsAbstract)
        {
            throw new InvalidAttributeException("The instance cannot be abstract.");
        }
    }
}
