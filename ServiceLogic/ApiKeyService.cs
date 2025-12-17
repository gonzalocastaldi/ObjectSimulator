using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;

namespace ServiceLogic;

public class ApiKeyService(IApiKeyRepository apiKeyRepository) : IApiKeyService
{
    private readonly IApiKeyRepository _apiKeyRepository = apiKeyRepository;

    public void CheckIfApiKeyIsValid(ApiKey apiKey)
    {
        try
        {
            if(apiKey == null)
            {
                throw new InvalidApiKeyException("API key is not valid.");
            }

            _apiKeyRepository.CheckIfApiKeyIsValid(apiKey);
        }
        catch(InvalidApiKeyException ex)
        {
            throw new InvalidApiKeyException(ex.Message);
        }
    }
}
