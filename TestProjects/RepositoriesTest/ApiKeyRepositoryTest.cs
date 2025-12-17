using DataAccess.Repositories;
using Domain;
using Domain.CustomExceptions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace RepositoriesTest;

[TestClass]
public class ApiKeyRepositoryTest
{
    private Mock<DbSet<ApiKey>>? _mockSet;
    private Mock<DbContext>? _apiKeyContextMock;
    private ApiKeyRepository? _apiKeyRepository;

    [TestInitialize]
    public void Initialize()
    {
        var apiKeyData = new List<ApiKey>().AsQueryable();

        _mockSet = new Mock<DbSet<ApiKey>>();
        _mockSet.As<IQueryable<ApiKey>>().Setup(m => m.Provider).Returns(apiKeyData.Provider);
        _mockSet.As<IQueryable<ApiKey>>().Setup(m => m.Expression).Returns(apiKeyData.Expression);
        _mockSet.As<IQueryable<ApiKey>>().Setup(m => m.ElementType).Returns(apiKeyData.ElementType);
        _mockSet.As<IQueryable<ApiKey>>().Setup(m => m.GetEnumerator()).Returns(apiKeyData.GetEnumerator());

        _apiKeyContextMock = new Mock<DbContext>();
        _apiKeyContextMock.Setup(m => m.Set<ApiKey>()).Returns(_mockSet.Object);

        _apiKeyRepository = new ApiKeyRepository(_apiKeyContextMock.Object);
    }

    [TestMethod]
    public void CheckIfApiKeyAlreadyExists_WhenApiKeyIsNull_ShouldThrowInvalidApiKeyException()
    {
        Assert.ThrowsException<InvalidApiKeyException>(() => _apiKeyRepository.CheckIfApiKeyIsValid(null));
    }

    [TestMethod]
    public void CheckIfApiKeyAlreadyExists_WhenApiKeyDoesNotExist_ShouldThrowInvalidApiKeyException()
    {
        var apiKey = new ApiKey { Id = Guid.NewGuid() };

        Assert.ThrowsException<InvalidApiKeyException>(() => _apiKeyRepository.CheckIfApiKeyIsValid(apiKey));
    }

    [TestMethod]
    public void CheckIfApiKeyAlreadyExists_WhenApiKeyExists_ShouldNotThrowException()
    {
        var existingApiKey = new ApiKey { Id = Guid.NewGuid() };

        var apiKeyData = new List<ApiKey> { existingApiKey }.AsQueryable();
        _mockSet!.As<IQueryable<ApiKey>>().Setup(m => m.Provider).Returns(apiKeyData.Provider);
        _mockSet.As<IQueryable<ApiKey>>().Setup(m => m.Expression).Returns(apiKeyData.Expression);
        _mockSet.As<IQueryable<ApiKey>>().Setup(m => m.ElementType).Returns(apiKeyData.ElementType);
        _mockSet.As<IQueryable<ApiKey>>().Setup(m => m.GetEnumerator()).Returns(apiKeyData.GetEnumerator());

        try
        {
            _apiKeyRepository!.CheckIfApiKeyIsValid(existingApiKey);
            Assert.IsTrue(true);
        }
        catch
        {
            Assert.Fail("Exception was thrown when it shouldn't have been.");
        }
    }
}
