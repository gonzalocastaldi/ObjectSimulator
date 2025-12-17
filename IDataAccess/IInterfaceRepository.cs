using Domain;

namespace IDataAccess;

public interface IInterfaceRepository
{
    void Add(Interface anInterface);
    void CheckIfInterfaceAlreadyExists(Interface anInterface);
    void DeleteInterface(Guid id);

    IEnumerable<Interface> GetAllInterfaces();

    Interface GetInterfaceById(Guid id);

    Interface GetInterfaceByName(string interfaceName);
}
