namespace Domain;

public interface INamespaceComponent
{
    string Name { get; set; }
    Namespace? Parent { get; set; }
    List<Namespace> Children { get; }

    void AddNamespace(Namespace component);
}
