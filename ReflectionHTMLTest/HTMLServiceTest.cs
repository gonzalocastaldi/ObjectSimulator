using Models.Responses.MethodExecutionResponse;
using ReflectionHTML;

namespace ReflectionHTMLTest;

[TestClass]
public class HTMLServiceTest
{
    private HTMLService? _htmlService;

    [TestInitialize]
    public void Setup()
    {
        _htmlService = new HTMLService();
    }

    [TestMethod]
    public void Transform_WhenResponseContainsMethodSignature_ShouldFormatCorrectly()
    {
        var response = new ExecutionResponse
        {
            Response = "MethodA -> MethodB\nSome details"
        };

        var result = _htmlService!.Transform(response);

        var expectedHtml = "<div style='font-family: \'Segoe UI\', \'Roboto\', \'Helvetica Neue\', \'Arial\', \'Noto Sans\', \'sans-serif\', \'Apple Color Emoji\', \'Segoe UI Emoji\', \'Segoe UI Symbol\', \'Noto Color Emoji\'; background-color: #282c34; color: #abb2bf; padding: 15px; border-radius: 8px; white-space: pre-wrap;\' >\n" +
                           "  <div style='display: flex; align-items: center; margin-bottom: 5px; padding-left: 0px;'>\n" +
                           "    <span style='font-weight: bold; color: #e06c75; margin-right: 5px;'>MethodA</span>\n" +
                           "    <span style='color: #56b6c2; margin-right: 5px;'>-></span>\n" +
                           "    <span style='color: #98c379;'>MethodB</span>\n" +
                           "  </div>\n" +
                           "  <div style='color: #61afef; margin-bottom: 3px; padding-left: 0px;'>Some details</div>\n" +
                           "</div>";

        Assert.AreEqual(expectedHtml, result);
    }

    [TestMethod]
    public void Transform_WhenResponseHasMultipleLines_ShouldFormatAllLines()
    {
        var response = new ExecutionResponse
        {
            Response = "MethodA -> MethodB\nLine 1\nMethodC -> MethodD\nLine 2"
        };

        var result = _htmlService!.Transform(response);

        var expectedHtml = "<div style='font-family: \'Segoe UI\', \'Roboto\', \'Helvetica Neue\', \'Arial\', \'Noto Sans\', \'sans-serif\', \'Apple Color Emoji\', \'Segoe UI Emoji\', \'Segoe UI Symbol\', \'Noto Color Emoji\'; background-color: #282c34; color: #abb2bf; padding: 15px; border-radius: 8px; white-space: pre-wrap;\' >\n" +
                           "  <div style='display: flex; align-items: center; margin-bottom: 5px; padding-left: 0px;'>\n" +
                           "    <span style='font-weight: bold; color: #e06c75; margin-right: 5px;'>MethodA</span>\n" +
                           "    <span style='color: #56b6c2; margin-right: 5px;'>-></span>\n" +
                           "    <span style='color: #98c379;'>MethodB</span>\n" +
                           "  </div>\n" +
                           "  <div style='color: #61afef; margin-bottom: 3px; padding-left: 0px;'>Line 1</div>\n" +
                           "  <div style='display: flex; align-items: center; margin-bottom: 5px; padding-left: 0px;'>\n" +
                           "    <span style='font-weight: bold; color: #e06c75; margin-right: 5px;'>MethodC</span>\n" +
                           "    <span style='color: #56b6c2; margin-right: 5px;'>-></span>\n" +
                           "    <span style='color: #98c379;'>MethodD</span>\n" +
                           "  </div>\n" +
                           "  <div style='color: #61afef; margin-bottom: 3px; padding-left: 0px;'>Line 2</div>\n" +
                           "</div>";

        Assert.AreEqual(expectedHtml, result);
    }

    [TestMethod]
    public void Transform_WhenLineHasExtraSpaces_ShouldTrimCorrectly()
    {
        var response = new ExecutionResponse
        {
            Response = "  MethodA  ->  MethodB  \n  Some details  "
        };

        var result = _htmlService!.Transform(response);

        var expectedHtml = "<div style='font-family: \'Segoe UI\', \'Roboto\', \'Helvetica Neue\', \'Arial\', \'Noto Sans\', \'sans-serif\', \'Apple Color Emoji\', \'Segoe UI Emoji\', \'Segoe UI Symbol\', \'Noto Color Emoji\'; background-color: #282c34; color: #abb2bf; padding: 15px; border-radius: 8px; white-space: pre-wrap;\' >\n" +
                           "  <div style='display: flex; align-items: center; margin-bottom: 5px; padding-left: 30px;'>\n" +
                           "    <span style='font-weight: bold; color: #e06c75; margin-right: 5px;'>MethodA</span>\n" +
                           "    <span style='color: #56b6c2; margin-right: 5px;'>-></span>\n" +
                           "    <span style='color: #98c379;'>MethodB</span>\n" +
                           "  </div>\n" +
                           "  <div style='color: #61afef; margin-bottom: 3px; padding-left: 30px;'>Some details  </div>\n" +
                           "</div>";

        Assert.AreEqual(expectedHtml, result);
    }

    [TestMethod]
    public void GetFormatName_ShouldReturnTextHtml()
    {
        var formatName = _htmlService!.GetFormatName();

        Assert.AreEqual("text/html", formatName);
    }
}
