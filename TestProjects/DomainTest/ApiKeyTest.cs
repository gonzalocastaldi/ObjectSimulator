using Domain;

namespace DomainTest;

[TestClass]
public class ApiKeyTest
{
    [TestMethod]
    public void CreateApiKey_WhenInfoIsCorrect_ShouldCreateApiKey()
    {
        var apiKey = new ApiKey();

        Assert.IsNotNull(apiKey);
    }

    [TestMethod]
    public void CreateApiKeyAndSetId_WhenInfoIsCorrect_ShouldSetId()
    {
        var apiKey = new ApiKey();
        apiKey.Id = Guid.NewGuid();

        Assert.AreNotEqual(Guid.Empty, apiKey.Id);
    }
}
