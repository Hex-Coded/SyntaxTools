namespace SyntaxTools;

public static class SyntaxScopes
{
    public static readonly SyntaxScope Text = new("text");
    public static readonly SyntaxScope Identifier = new("identifier");
    public static readonly SyntaxScope Keyword = new("keyword");
    public static readonly SyntaxScope KeywordControl = new("keyword.control");
    public static readonly SyntaxScope KeywordDeclaration = new("keyword.declaration");
    public static readonly SyntaxScope Type = new("type");
    public static readonly SyntaxScope TypeBuiltin = new("type.builtin");
    public static readonly SyntaxScope TypeDeclaration = new("type.declaration");
    public static readonly SyntaxScope Function = new("function");
    public static readonly SyntaxScope FunctionDeclaration = new("function.declaration");
    public static readonly SyntaxScope Variable = new("variable");
    public static readonly SyntaxScope VariableParameter = new("variable.parameter");
    public static readonly SyntaxScope Property = new("property");
    public static readonly SyntaxScope Namespace = new("namespace");
    public static readonly SyntaxScope Number = new("constant.numeric");
    public static readonly SyntaxScope String = new("string");
    public static readonly SyntaxScope Character = new("string.character");
    public static readonly SyntaxScope Comment = new("comment");
    public static readonly SyntaxScope CommentLine = new("comment.line");
    public static readonly SyntaxScope CommentBlock = new("comment.block");
    public static readonly SyntaxScope Preprocessor = new("preprocessor");
    public static readonly SyntaxScope Operator = new("operator");
    public static readonly SyntaxScope Punctuation = new("punctuation");
    public static readonly SyntaxScope Attribute = new("attribute");
    public static readonly SyntaxScope Support = new("support");
}
