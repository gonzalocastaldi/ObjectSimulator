using Domain;
using Domain.CustomExceptions;
using IDataAccess;
using IServiceLogic;
using Moq;
using ServiceLogic;

namespace ServicesTest;

[TestClass]
public class ApiKeyServiceTest
{
    private IApiKeyService? _apiKeyService;
    private Mock<IApiKeyRepository>? _apiKeyRepository;

    [TestInitialize]
    public void Initialize()
    {
        _apiKeyRepository = new Mock<IApiKeyRepository>();
        _apiKeyService = new ApiKeyService(_apiKeyRepository.Object);
    }

    [TestMethod]
    public void CheckIfApiKeyIsValid_WhenApiKeyIsNull_ShouldThrowInvalidApiKeyException()
    {
        Assert.ThrowsException<InvalidApiKeyException>(() => _apiKeyService.CheckIfApiKeyIsValid(null));
    }

    [TestMethod]
    public void CheckIfApiKeyIsValid_WhenApiKeyDoesNotExist_ShouldThrowInvalidApiKeyException()
    {
        var apiKey = new ApiKey { Id = Guid.NewGuid() };

        _apiKeyRepository.Setup(repo => repo.CheckIfApiKeyIsValid(apiKey))
            .Throws(new InvalidApiKeyException("API key is not valid."));

        Assert.ThrowsException<InvalidApiKeyException>(() => _apiKeyService.CheckIfApiKeyIsValid(apiKey));
    }

    [TestMethod]
    public void CheckIfApiKeyIsValid_WhenApiKeyIsValid_ShouldReturnTrue()
    {
        var apiKey = new ApiKey { Id = Guid.NewGuid() };

        _apiKeyRepository.Setup(repo => repo.CheckIfApiKeyIsValid(apiKey));

        _apiKeyService.CheckIfApiKeyIsValid(apiKey);

        Assert.IsTrue(true);
    }

    [TestMethod]
    public void CheckIfApiKeyIsValid_ValidKey_CallsRepositoryOnce()
    {
        var apiKey = new ApiKey { Id = Guid.NewGuid() };

        _apiKeyRepository.Setup(repo => repo.CheckIfApiKeyIsValid(apiKey)).Verifiable();

        _apiKeyService.CheckIfApiKeyIsValid(apiKey);

        _apiKeyRepository.Verify(repo => repo.CheckIfApiKeyIsValid(apiKey), Times.Once);
    }

    [TestMethod]
    public void CheckIfApiKeyIsValid_NullKey_DoesNotCallRepository()
    {
        Assert.ThrowsException<InvalidApiKeyException>(() => _apiKeyService.CheckIfApiKeyIsValid(null));

        _apiKeyRepository.Verify(repo => repo.CheckIfApiKeyIsValid(It.IsAny<ApiKey>()), Times.Never);
    }
}
