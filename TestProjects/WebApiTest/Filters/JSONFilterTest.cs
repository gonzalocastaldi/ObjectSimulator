using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ObjectSimulator.Filters;

[TestClass]
public class JSONFilterTest
{
    [TestMethod]
    public void ConfigureJSONFilter_InvalidModelState_ReturnsBadRequestWithExpectedMessage()
    {
        var services = new ServiceCollection();
        JSONFilter.ConfigureJSONFilter(services);
        var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<ApiBehaviorOptions>>().Value;

        var context = new ActionContext();
        var result = options.InvalidModelStateResponseFactory(context) as BadRequestObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(StatusCodes.Status400BadRequest, result.StatusCode);

        var problem = result.Value.GetType().GetProperty("code") != null && result.Value.GetType().GetProperty("message") != null
            ? result.Value
            : null;

        Assert.IsNotNull(problem);
        Assert.AreEqual(StatusCodes.Status400BadRequest, (int)problem.GetType().GetProperty("code").GetValue(problem));
        Assert.AreEqual("Error de validación de datos: faltan o son erróneos uno o más campos.", (string)problem.GetType().GetProperty("message").GetValue(problem));
    }
}
