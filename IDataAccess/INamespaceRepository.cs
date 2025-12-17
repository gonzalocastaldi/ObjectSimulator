using Domain;

namespace IDataAccess;

public interface INamespaceRepository
{
    void Add(Namespace namespaceToAdd);
    public IEnumerable<Namespace> GetAllNamespaces();
    public Namespace? GetNamespaceById(Guid id);

    public Namespace? GetNamespaceByName(string namespaceName);

    public void AddNamespace(Namespace parentNamespace, Namespace namespaceToAdd);
    public void AddClass(Namespace namespaceToAddClass, Class classToAdd);

    public void AddInterface(Namespace namespaceToAddInterface, Interface interfaceToAdd);

    public bool Exists(string name);
}
