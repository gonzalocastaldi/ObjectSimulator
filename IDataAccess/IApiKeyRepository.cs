using Domain;

namespace IDataAccess;

public interface IApiKeyRepository
{
    public void CheckIfApiKeyIsValid(ApiKey apiKey);
}
