using Models.Responses.MethodExecutionResponse;
using ReflectionTextPlain;

namespace ReflectionTextPlainTest;

[TestClass]
public class TextPlainServiceTest
{
    private TextPlainService? _textPlainService;

    [TestInitialize]
    public void Setup()
    {
        _textPlainService = new TextPlainService();
    }

    [TestMethod]
    public void Transform_WhenResponseIsValid_ShouldReturnResponseText()
    {
        var response = new ExecutionResponse { Response = "Test Response" };

        var result = _textPlainService.Transform(response);

        Assert.AreEqual("Test Response", result);
    }

    [TestMethod]
    public void Transform_WhenResponseIsEmpty_ShouldReturnEmptyString()
    {
        var response = new ExecutionResponse { Response = string.Empty };

        var result = _textPlainService.Transform(response);

        Assert.AreEqual(string.Empty, result);
    }

    [TestMethod]
    public void Transform_WhenResponseIsNull_ShouldReturnNull()
    {
        var response = new ExecutionResponse { Response = null };

        var result = _textPlainService.Transform(response);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetFormatName_ShouldReturnTextPlain()
    {
        var formatName = _textPlainService.GetFormatName();

        Assert.AreEqual("text/plain", formatName);
    }
}
