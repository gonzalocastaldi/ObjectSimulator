using Microsoft.AspNetCore.Mvc;

namespace ObjectSimulator.Filters;

public static class JSONFilter
{
    public static void ConfigureJSONFilter(this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(opts =>
        {
            opts.InvalidModelStateResponseFactory = ctx =>
            {
                var problem = new
                {
                    code = StatusCodes.Status400BadRequest,
                    message = "Error de validación de datos: faltan o son erróneos uno o más campos.",
                };
                return new BadRequestObjectResult(problem);
            };
        });
    }
}
