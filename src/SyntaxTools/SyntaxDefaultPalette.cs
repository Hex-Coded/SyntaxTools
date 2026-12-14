using System.Collections.ObjectModel;

namespace SyntaxTools;

public static class SyntaxDefaultPalette
{
    public static IReadOnlyDictionary<string, string> Colors { get; } = new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["text"] = "#D2DCEB",
        ["identifier"] = "#D2DCEB",
        ["keyword"] = "#C586C0",
        ["keyword.control"] = "#C586C0",
        ["type"] = "#82B5F5",
        ["type.declaration"] = "#4EC9B0",
        ["type.user"] = "#4EC9B0",
        ["class"] = "#4EC9B0",
        ["shape"] = "#B5CEA8",
        ["compartment"] = "#C586C0",
        ["struct"] = "#4EC9B0",
        ["enum"] = "#B5CEA8",
        ["function"] = "#DCDCAA",
        ["function.builtin"] = "#F2B77C",
        ["function.builtin.audio"] = "#58D6FF",
        ["function.builtin.metrics"] = "#A7E36B",
        ["variable"] = "#9CDCFE",
        ["variable.parameter"] = "#80B8E8",
        ["variable.material"] = "#C8B6FF",
        ["variable.builtin"] = "#F2B77C",
        ["variable.builtin.audio"] = "#58D6FF",
        ["variable.builtin.metrics"] = "#A7E36B",
        ["property"] = "#83D6C8",
        ["property.swizzle"] = "#4EC9B0",
        ["namespace"] = "#F2B77C",
        ["constant"] = "#B5CEA8",
        ["constant.numeric"] = "#B5CEA8",
        ["constant.language"] = "#C586C0",
        ["constant.named"] = "#4FC1FF",
        ["string"] = "#FFAD88",
        ["comment"] = "#78A98A",
        ["preprocessor"] = "#BB86FC",
        ["semantic"] = "#E59C9C",
        ["register"] = "#E59C9C",
        ["attribute"] = "#E4A15C",
        ["attribute.tag"] = "#E4A15C",
        ["attribute.number"] = "#B5CEA8",
        ["attribute.argument"] = "#CE9178",
        ["attribute.bracket"] = "#C8C8D2",
        ["support"] = "#F2B77C",
        ["support.builtin"] = "#F2B77C",
        ["operator"] = "#D2DCEB",
        ["punctuation"] = "#D2DCEB",
    });

    public static string Resolve(SyntaxScope scope) => TryResolve(scope, out string color) ? color : Colors[SyntaxScopes.Text.Value];

    public static bool TryResolve(SyntaxScope scope, out string color)
    {
        while(!scope.IsEmpty)
        {
            if(Colors.TryGetValue(scope.Value, out string? value))
            {
                color = value;
                return true;
            }
            scope = scope.Parent;
        }
        color = Colors[SyntaxScopes.Text.Value];
        return false;
    }
}
