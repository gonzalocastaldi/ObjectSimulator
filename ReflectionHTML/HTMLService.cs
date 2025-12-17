using Models.Responses.MethodExecutionResponse;
using TransformerReflection;

namespace ReflectionHTML;

public class HTMLService : ITransform
{
    public string Transform(ExecutionResponse response)
    {
        var lines = response.Response.Split('\n');
        var html = "<div style='font-family: \'Segoe UI\', \'Roboto\', \'Helvetica Neue\', \'Arial\', \'Noto Sans\', \'sans-serif\', \'Apple Color Emoji\', \'Segoe UI Emoji\', \'Segoe UI Symbol\', \'Noto Color Emoji\'; background-color: #282c34; color: #abb2bf; padding: 15px; border-radius: 8px; white-space: pre-wrap;\' >\n";

        foreach(var line in lines)
        {
            var leadingSpaces = line.TakeWhile(char.IsWhiteSpace).Count();
            var trimmedLine = line.TrimStart();
            var indentationStyle = $"padding-left: {leadingSpaces * 15}px;";

            if(trimmedLine.Contains("->"))
            {
                var parts = trimmedLine.Split("->");
                html += $"  <div style='display: flex; align-items: center; margin-bottom: 5px; {indentationStyle}'>\n";
                html += $"    <span style='font-weight: bold; color: #e06c75; margin-right: 5px;'>{parts[0].Trim()}</span>\n";
                html += "    <span style='color: #56b6c2; margin-right: 5px;'>-></span>\n";
                html += $"    <span style='color: #98c379;'>{parts[1].Trim()}</span>\n";
                html += "  </div>\n";
            }
            else
            {
                html += $"  <div style='color: #61afef; margin-bottom: 3px; {indentationStyle}'>{trimmedLine}</div>\n";
            }
        }

        html += "</div>";
        return html;
    }

    public string GetFormatName()
    {
        return "text/html";
    }
}
