using Interface = Domain.Interface;

namespace IServiceLogic;

public interface IInterfaceService
{
    public void CreateInterface(Interface newInterface);
    public void CheckIfInterfaceAlreadyExists(Interface anInterface);
    public void DeleteInterface(Guid id);
    public IEnumerable<Interface> GetAllInterfaces();
    public Interface GetInterfaceById(Guid id);
    public Interface GetInterfaceByName(string interfaceName);
}
