namespace SyntaxTools;

public static class SyntaxScopeResolution
{
    public static IReadOnlyList<SyntaxScope> Candidates(SyntaxScope scope, IReadOnlyCollection<string>? languageSuffixes = null)
    {
        List<SyntaxScope> result = new();
        if(scope.IsEmpty)
            return result;
        string[] parts = scope.Value.Split('.');
        if(parts.Length > 1 && languageSuffixes != null && languageSuffixes.Contains(parts[parts.Length - 1], StringComparer.OrdinalIgnoreCase))
        {
            string language = parts[parts.Length - 1];
            for(int length = parts.Length - 1; length >= 1; length--)
                result.Add(new SyntaxScope(string.Join(".", parts, 0, length) + "." + language));
            scope = new SyntaxScope(string.Join(".", parts, 0, parts.Length - 1));
        }
        while(!scope.IsEmpty)
        {
            result.Add(scope);
            scope = scope.Parent;
        }
        return result;
    }
}
