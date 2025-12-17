using Models.Responses.MethodExecutionResponse;

namespace TransformerReflection;

public interface ITransform
{
    string Transform(ExecutionResponse response);
    string GetFormatName();
}
