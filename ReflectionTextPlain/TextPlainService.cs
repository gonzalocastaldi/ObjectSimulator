using Models.Responses.MethodExecutionResponse;
using TransformerReflection;

namespace ReflectionTextPlain;

public class TextPlainService : ITransform
{
    public string Transform(ExecutionResponse response)
    {
        return response.Response;
    }

    public string GetFormatName()
    {
        return "text/plain";
    }
}
