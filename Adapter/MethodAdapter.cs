using Domain;
using Domain.CustomExceptions;
using IAdapter;
using IServiceLogic;
using Models.Requests.MethodRequests;
using Models.Responses.MethodResponses;

namespace Adapter;

public class MethodAdapter(IMethodService methodService, IObjectAdapter objectAdapter, IClassAdapter classAdapter) : IMethodAdapter
{
    private readonly IMethodService _methodService = methodService;
    private readonly IObjectAdapter _objectAdapter = objectAdapter;
    private readonly IClassAdapter _classAdapter = classAdapter;

    public List<GetMethodResponse> GetAllMethods()
    {
        try
        {
            var methodsInDb = _methodService.GetAllMethods();
            var methodsToReturn = methodsInDb.Select(_objectAdapter.ConvertMethodToGetMethodResponse).ToList();
            return methodsToReturn;
        }
        catch(InvalidMethodException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al obtener todos los métodos: {ex.Message}");
        }
    }

    public GetMethodResponse GetMethodById(Guid methodId)
    {
        try
        {
            Method methodInDb = _methodService.GetMethodById(methodId);
            GetMethodResponse methodToReturn = _objectAdapter.ConvertMethodToGetMethodResponse(methodInDb);
            return methodToReturn;
        }
        catch(InvalidMethodException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al obtener el método con ID {methodId}: {ex.Message}");
        }
    }

    public CreateMethodResponse CreateMethod(CreateMethodRequest methodToCreateRequest, Guid classId)
    {
        try
        {
            var methodToCreate = _objectAdapter.ConvertCreateMethodRequestOnlyToMethod(methodToCreateRequest, classId);
            _classAdapter.AddMethod(classId, methodToCreate);
            _methodService.CreateMethod(methodToCreate);
            if(methodToCreateRequest.InvokedMethods != null)
            {
                AddInvokedMethods(methodToCreate, methodToCreateRequest.InvokedMethods);
            }

            var methodResponse = new CreateMethodResponse
            {
                Id = methodToCreate.Id,
            };

            return methodResponse;
        }
        catch(InvalidMethodException)
        {
            throw;
        }
        catch(RepeatedObjectException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al crear el método: {ex.Message}");
        }
    }

    public void DeleteMethod(Guid methodToDeleteId)
    {
        try
        {
            var methodToDelete = _methodService.GetMethodById(methodToDeleteId);
            _methodService.DeleteMethod(methodToDelete);
        }
        catch(InvalidMethodException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al eliminar el método con ID {methodToDeleteId}: {ex.Message}");
        }
    }

    public void UpdateMethod(UpdateMethodRequest updatedMethod, Guid methodToUpdateId)
    {
        try
        {
            var methodToUpdate = _methodService.GetMethodById(methodToUpdateId);
            var methodUpdated = _objectAdapter.ConvertUpdateMethodRequestToMethod(updatedMethod, methodToUpdate);
            _methodService.UpdateMethod(methodUpdated);
        }
        catch(InvalidMethodException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al actualizar el método con ID {methodToUpdateId}: {ex.Message}");
        }
    }

    public void AddParameter(Guid methodId, Parameter parameter)
    {
        try
        {
            Method methodInDb = _methodService.GetMethodById(methodId);
            parameter.Method = methodInDb;
            _methodService.AddParameter(methodInDb.Id, parameter);
        }
        catch(InvalidMethodException)
        {
            throw;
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
            throw new UnknownAdapterException($"Error al agregar el parámetro al método con ID {methodId}: {ex.Message}");
        }
    }

    public void AddVariable(Guid methodId, Variable variable)
    {
        try
        {
            Method methodInDb = _methodService.GetMethodById(methodId);
            variable.Method = methodInDb;
            _methodService.AddVariable(methodInDb.Id, variable);
        }
        catch(InvalidMethodException)
        {
            throw;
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
            throw new UnknownAdapterException($"Error al agregar la variable al método con ID {methodId}: {ex.Message}");
        }
    }

    public void AddInvokedMethods(Method method, List<string> invokedMethodsModel)
    {
        try
        {
            _methodService.AddInvokedMethods(method, method.Class!, invokedMethodsModel);
        }
        catch(InvalidMethodException)
        {
            throw;
        }
        catch(ObjectNotFoundException)
        {
            throw;
        }
        catch(Exception ex)
        {
            throw new UnknownAdapterException($"Error al agregar el método invocado al método con ID {method.Id}: {ex.Message}");
        }
    }
}
