using Domain;
using Domain.CustomExceptions;
using IAdapter;
using IServiceLogic;
using Models.Requests.VariableRequests;
using Models.Responses.VariableResponses;

namespace Adapter;

public class VariableAdapter(IVariableService variableService, IObjectAdapter objectAdapter) : IVariableAdapter
{
    private readonly IVariableService _variableService = variableService;
    private readonly IObjectAdapter _objectAdapter = objectAdapter;

    public List<GetVariableResponse> GetAllVariables()
    {
        try
        {
            var variablesInDb = _variableService.GetAllVariables();
            var variablesToReturn = variablesInDb.Select(_objectAdapter.ConvertVariableToGetVariableResponse).ToList();
            return variablesToReturn;
        }
        catch(InvalidVariableException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al obtener todas las variables: {ex.Message}");
        }
    }

    public GetVariableResponse GetVariableById(Guid variableId)
    {
        try
        {
            Variable variableInDb = _variableService.GetVariableById(variableId);
            GetVariableResponse variableToReturn = _objectAdapter.ConvertVariableToGetVariableResponse(variableInDb);
            return variableToReturn;
        }
        catch(InvalidVariableException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al obtener la variable con ID {variableId}: {ex.Message}");
        }
    }

    public CreateVariableResponse CreateVariable(CreateVariableRequest variableToCreateRequest)
    {
        if(variableToCreateRequest.Name == null)
        {
            throw new InvalidVariableException("Variable name cannot be null");
        }

        try
        {
            var variableToCreate = _objectAdapter.ConvertCreateVariableRequestToVariable(variableToCreateRequest);
            _variableService.CreateVariable(variableToCreate);

            var variableResponse = new CreateVariableResponse
            {
                Id = variableToCreate.Id,
            };

            return variableResponse;
        }
        catch(InvalidVariableException)
        {
            throw;
        }
        catch(RepeatedObjectException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al crear la variable: {ex.Message}");
        }
    }

    public void DeleteVariable(Guid variableToDeleteId)
    {
        try
        {
            var variableToDelete = _variableService.GetVariableById(variableToDeleteId);
            _variableService.DeleteVariable(variableToDelete);
        }
        catch(InvalidVariableException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al eliminar la variable con ID {variableToDeleteId}: {ex.Message}");
        }
    }
}
