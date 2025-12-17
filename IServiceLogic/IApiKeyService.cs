using Domain;

namespace IServiceLogic;

public interface IApiKeyService
{
    public void CheckIfApiKeyIsValid(ApiKey apiKey);
}
