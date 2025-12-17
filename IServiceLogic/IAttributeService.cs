using Models.Responses.ClassResponses;
using Attribute = Domain.Attribute;

namespace IServiceLogic;
public interface IAttributeService
{
    public void CreateAttribute(Attribute attribute);
    public void UpdateAttribute(Attribute attribute);
    public void DeleteAttribute(Guid id);
    public IEnumerable<Attribute> GetAllAttributes();
    public Attribute GetAttributeById(Guid id);
    public void ValidateAttributeNameUniquenessInClass(Attribute attributeToUpdate);
    public void ValidateAttributeNameUniquenessInClassWithClass(Attribute attributeToUpdate, GetClassResponse classToCheck);
}
