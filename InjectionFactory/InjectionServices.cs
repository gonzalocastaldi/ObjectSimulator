using Adapter;
using DataAccess.Repositories;
using IAdapter;
using IDataAccess;
using IServiceLogic;
using Microsoft.Extensions.DependencyInjection;
using ServiceLogic;

namespace InjectionFactory;

public static class InjectionServices
{
    public static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IAttributeRepository, AttributeRepository>();
        services.AddScoped<IClassRepository, ClassRepository>();
        services.AddScoped<IMethodRepository, MethodRepository>();
        services.AddScoped<IParameterRepository, ParameterRepository>();
        services.AddScoped<IVariableRepository, VariableRepository>();
        services.AddScoped<INamespaceRepository, NamespaceRepository>();
        services.AddScoped<IInterfaceRepository, InterfaceRepository>();
        services.AddScoped<IApiKeyRepository, ApiKeyRepository>();

        services.AddScoped<IClassService, ClassService>();
        services.AddScoped<IMethodExecutionService, MethodExecutionService>();
        services.AddScoped<IMethodService, MethodService>();
        services.AddScoped<IAttributeService, AttributeService>();
        services.AddScoped<IParameterService, ParameterService>();
        services.AddScoped<IVariableService, VariableService>();
        services.AddScoped<IInterfaceService, InterfaceService>();
        services.AddScoped<INamespaceService, NamespaceService>();
        services.AddScoped<IApiKeyService, ApiKeyService>();

        services.AddScoped<IClassAdapter, ClassAdapter>();
        services.AddScoped<IMethodExecutionAdapter, MethodExecutionAdapter>();
        services.AddScoped<IMethodAdapter, MethodAdapter>();
        services.AddScoped<IAttributeAdapter, AttributeAdapter>();
        services.AddScoped<IParameterAdapter, ParameterAdapter>();
        services.AddScoped<IVariableAdapter, VariableAdapter>();
        services.AddScoped<IObjectAdapter, ObjectAdapter>();
        services.AddScoped<INamespaceAdapter, NamespaceAdapter>();
        services.AddScoped<IInterfaceAdapter, InterfaceAdapter>();
    }
}
