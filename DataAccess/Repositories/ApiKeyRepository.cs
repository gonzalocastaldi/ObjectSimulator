using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class ApiKeyRepository(DbContext dbContext) : IApiKeyRepository
{
    private readonly DbContext _dbContext = dbContext;

    public void CheckIfApiKeyIsValid(ApiKey apiKey)
    {
        var existingApiKey = _dbContext.Set<ApiKey>().FirstOrDefault(a => a.Id == apiKey.Id);
        if(existingApiKey == null)
        {
            throw new InvalidApiKeyException("API key is not valid.");
        }
    }
}
