namespace CatShark.Tokens;

public record TokenType(string Value);

public record Token(string Literal, TokenType Type);

public static class TokenTypes
{
    // special tokens
    public static readonly TokenType EOF = new("");
    public static readonly TokenType ILLEGAL = new("ILLEGAL");

    // identifiers + literals
    public static readonly TokenType IDENT = new("IDENT");
    public static readonly TokenType INT = new("INT");

    // operators
    public static readonly TokenType ASSIGN = new("=");
    public static readonly TokenType PLUS = new("+");

    // delimiters
    public static readonly TokenType COMMA = new(",");
    public static readonly TokenType SEMICOLON = new(";");
    public static readonly TokenType LPAREN = new("(");
    public static readonly TokenType RPAREN = new(")");
    public static readonly TokenType LBRACE = new("{");
    public static readonly TokenType RBRACE = new("}");

    // keywords
    public static readonly TokenType FUNCTION = new("function");
    public static readonly TokenType LET = new("let");
}
