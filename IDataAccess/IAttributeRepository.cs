using Attribute = Domain.Attribute;
namespace IDataAccess;

public interface IAttributeRepository
{
    void Add(Attribute attribute);
    public void UpdateAttribute(Attribute attribute);
    public void DeleteAttribute(Guid id);
    public IEnumerable<Attribute> GetAllAttributes();
    public Attribute GetAttributeById(Guid id);
}
