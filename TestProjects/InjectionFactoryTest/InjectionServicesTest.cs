using Adapter;
using DataAccess.Repositories;
using IAdapter;
using IDataAccess;
using InjectionFactory;
using IServiceLogic;
using Microsoft.Extensions.DependencyInjection;
using ServiceLogic;

namespace InjectionFactoryTest;

[TestClass]
public class InjectionServicesTests
{
    [TestMethod]
    public void AddServices_ShouldRegisterAllDependencies()
    {
        var services = new ServiceCollection();
        var expectedRegistrations = new List<(Type ServiceType, Type ImplementationType, ServiceLifetime Lifetime)>
    {
        (typeof(IAttributeRepository), typeof(AttributeRepository), ServiceLifetime.Scoped),
        (typeof(IClassRepository), typeof(ClassRepository), ServiceLifetime.Scoped),
        (typeof(IMethodRepository), typeof(MethodRepository), ServiceLifetime.Scoped),
        (typeof(IParameterRepository), typeof(ParameterRepository), ServiceLifetime.Scoped),
        (typeof(IVariableRepository), typeof(VariableRepository), ServiceLifetime.Scoped),
        (typeof(IClassService), typeof(ClassService), ServiceLifetime.Scoped),
        (typeof(IMethodExecutionService), typeof(MethodExecutionService), ServiceLifetime.Scoped),
        (typeof(IMethodService), typeof(MethodService), ServiceLifetime.Scoped),
        (typeof(IAttributeService), typeof(AttributeService), ServiceLifetime.Scoped),
        (typeof(IParameterService), typeof(ParameterService), ServiceLifetime.Scoped),
        (typeof(IVariableService), typeof(VariableService), ServiceLifetime.Scoped),
        (typeof(IClassAdapter), typeof(ClassAdapter), ServiceLifetime.Scoped),
        (typeof(IMethodExecutionAdapter), typeof(MethodExecutionAdapter), ServiceLifetime.Scoped),
        (typeof(IMethodAdapter), typeof(MethodAdapter), ServiceLifetime.Scoped),
        (typeof(IAttributeAdapter), typeof(AttributeAdapter), ServiceLifetime.Scoped),
        (typeof(IParameterAdapter), typeof(ParameterAdapter), ServiceLifetime.Scoped),
        (typeof(IVariableAdapter), typeof(VariableAdapter), ServiceLifetime.Scoped),
        (typeof(IObjectAdapter), typeof(ObjectAdapter), ServiceLifetime.Scoped)
    };

        InjectionServices.AddServices(services);

        foreach(var (serviceType, implementationType, lifetime) in expectedRegistrations)
        {
            Assert.IsTrue(services.Any(sd => sd.ServiceType == serviceType && sd.ImplementationType == implementationType && sd.Lifetime == lifetime),
                $"Service {serviceType.Name} with implementation {implementationType.Name} and lifetime {lifetime} was not registered.");
        }
    }
}
