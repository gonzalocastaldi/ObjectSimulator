using Domain;
using Models.Requests.AttributeRequests;
using Models.Requests.ClassRequests;
using Models.Requests.InterfaceRequests;
using Models.Requests.MethodRequests;
using Models.Requests.NamespaceRequests;
using Models.Requests.ParameterRequests;
using Models.Requests.VariableRequests;
using Models.Responses.AttributeResponses;
using Models.Responses.ClassResponses;
using Models.Responses.InterfaceResponses;
using Models.Responses.MethodResponses;
using Models.Responses.NamespaceResponses;
using Models.Responses.ParameterResponses;
using Models.Responses.VariableResponses;
using Attribute = Domain.Attribute;

namespace IAdapter;

public interface IObjectAdapter
{
    public GetClassResponse ConvertClassToGetClassResponse(Class classToConvert);

    public Class ConvertCreateClassRequestToClass(CreateClassRequest classRequestToConvert);

    public Class ConvertUpdateClassRequestToClass(UpdateClassRequest updatedClassRequest, Class classToUpdate);

    public GetMethodResponse ConvertMethodToGetMethodResponse(Method methodToConvert);

    public Method ConvertCreateMethodRequestToMethod(CreateMethodRequest methodRequestToConvert, Class methodClass);
    public Method ConvertCreateMethodRequestOnlyToMethod(CreateMethodRequest methodRequestToConvert, Guid classId);

    public GetAttributeResponse ConvertAttributeToGetAttributeResponse(Attribute attributeToConvert);

    public Attribute ConvertCreateAttributeRequestToAttribute(CreateAttributeRequest attributeRequestToConvert);

    public GetParameterResponse ConvertParameterToGetParameterResponse(Parameter parameterToConvert);

    public Parameter ConvertCreateParameterRequestToParameter(CreateParameterRequest parameterRequestToConvert);

    public GetVariableResponse ConvertVariableToGetVariableResponse(Variable variableToConvert);

    public Variable ConvertCreateVariableRequestToVariable(CreateVariableRequest variableRequestToConvert);
    public Method ConvertUpdateMethodRequestToMethod(UpdateMethodRequest updatedMethodRequest, Method methodToUpdate);
    public Attribute ConvertUpdateAttributeRequestToAttribute(UpdateAttributeRequest updatedAttributeRequest, Attribute attributeToUpdate);

    public GetNamespaceResponse ConvertNamespaceToGetNamespaceResponse(Namespace namespaceToConvert);

    public Namespace ConvertCreateNamespaceRequestToNamespace(CreateNamespaceRequest namespaceRequestToConvert);
    public GetInterfaceResponse ConvertInterfaceToGetInterfaceResponse(Interface interfaceToConvert);
    public Interface ConvertCreateInterfaceRequestToInterface(CreateInterfaceRequest interfaceRequestToConvert);
}
