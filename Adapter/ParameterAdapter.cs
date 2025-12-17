using Domain.CustomExceptions;
using IAdapter;
using IServiceLogic;
using Models.Requests.ParameterRequests;
using Models.Responses.ParameterResponses;
using Parameter = Domain.Parameter;

namespace Adapter;

public class ParameterAdapter(IParameterService parameterService, IObjectAdapter objectAdapter) : IParameterAdapter
{
    private readonly IParameterService _parameterService = parameterService;
    private readonly IObjectAdapter _objectAdapter = objectAdapter;

    public List<GetParameterResponse> GetAllParameters()
    {
        try
        {
            var parametersInDb = _parameterService.GetAllParameters();
            var parametersToReturn = parametersInDb.Select(_objectAdapter.ConvertParameterToGetParameterResponse).ToList();
            return parametersToReturn;
        }
        catch(InvalidParameterException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al obtener todos los parámetros: {ex.Message}");
        }
    }

    public GetParameterResponse GetParameterById(Guid parameterId)
    {
        try
        {
            var parameter = _parameterService.GetParameterById(parameterId);
            if(parameter == null)
            {
                throw new ObjectNotFoundException($"Parameter with ID {parameterId} not found.");
            }

            var response = _objectAdapter.ConvertParameterToGetParameterResponse(parameter);
            if(response == null)
            {
                throw new UnknownAdapterException($"Error converting parameter with ID {parameterId}.");
            }

            return response;
        }
        catch(ObjectNotFoundException ex)
        {
            throw new ObjectNotFoundException($"Error retrieving parameter with ID {parameterId}: {ex.Message}");
        }
        catch(InvalidParameterException ex)
        {
            throw new InvalidParameterException($"Error retrieving parameter with ID {parameterId}: {ex.Message}");
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error retrieving parameter with ID {parameterId}: {ex.Message}");
        }
    }

    public CreateParameterResponse CreateParameter(CreateParameterRequest parameterToCreateRequest)
    {
        try
        {
            var parameterToCreate = _objectAdapter.ConvertCreateParameterRequestToParameter(parameterToCreateRequest);
            _parameterService.CreateParameter(parameterToCreate);

            var parameterResponse = new CreateParameterResponse
            {
                Id = parameterToCreate.Id,
            };

            return parameterResponse;
        }
        catch(InvalidParameterException)
        {
            throw;
        }
        catch(RepeatedObjectException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al crear el parámetro: {ex.Message}");
        }
    }

    public void DeleteParameter(Parameter parameterToDelete)
    {
        try
        {
            _parameterService.DeleteParameter(parameterToDelete);
        }
        catch(InvalidParameterException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al eliminar el parámetro con ID {parameterToDelete.Id}: {ex.Message}");
        }
    }
}
