using Domain;

namespace IServiceLogic;

public interface INamespaceService
{
    public void CreateNamespace(Namespace namespaceToCreate);
    public List<Namespace> GetAllNamespaces();
    public Namespace GetNamespaceById(Guid namespaceId);

    public Namespace GetNamespaceByName(string namespaceName);

    public void AddNamespace(Namespace parentNamespace, Namespace namespaceToAdd);

    public void AddClass(Namespace namespaceToAddClass, Class classToAdd);

    public void AddInterface(Namespace namespaceToAddInterface, Interface interfaceToAdd);

    public bool Exists(string name);
}
