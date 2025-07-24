namespace CatShark.Tokens;

public record TokenType(string Value);

public record Token(string Literal, TokenType Type);

public static class TokenTypes
{
    // special tokens
    public static readonly TokenType EoF = new("");
    public static readonly TokenType Illegal = new(TokenLiterals.Illegal);

    // identifiers + literals
    public static readonly TokenType Ident = new(TokenLiterals.Ident);
    public static readonly TokenType Int = new(TokenLiterals.Int);

    // operators
    public static readonly TokenType Assign = new(TokenLiterals.Assign);
    public static readonly TokenType Plus = new(TokenLiterals.Plus);

    // delimiters
    public static readonly TokenType Comma = new(TokenLiterals.Comma);
    public static readonly TokenType SemiColon = new(TokenLiterals.SemiColon);
    public static readonly TokenType LeftParen = new(TokenLiterals.LeftParen);
    public static readonly TokenType RightParen = new(TokenLiterals.RightParen);
    public static readonly TokenType LeftBrace = new(TokenLiterals.LeftBrace);
    public static readonly TokenType RightBrace = new(TokenLiterals.RightBrace);

    // keywords
    public static readonly TokenType Function = new(TokenLiterals.Function);
    public static readonly TokenType Let = new(TokenLiterals.Let);
}

public static class TokenLiterals
{
    public const string Assign = "=";
    public const string Plus = "+";
    public const string Comma = ",";
    public const string SemiColon = ";";
    public const string LeftParen = "(";
    public const string RightParen = ")";
    public const string LeftBrace = "{";
    public const string RightBrace = "}";
    public const string Function = "fn";
    public const string Let = "let";
    public const string Illegal = "ILLEGAL";
    public const string Ident = "IDENT";
    public const string Int = "INT";
}

public static class TokenLiteralsBytes
{
    public const byte Assign = (byte)'=';
    public const byte Plus = (byte)'+';
    public const byte Comma = (byte)',';
    public const byte SemiColon = (byte)';';
    public const byte LeftParen = (byte)'(';
    public const byte RightParen = (byte)')';
    public const byte LeftBrace = (byte)'{';
    public const byte RightBrace = (byte)'}';
    public const string Function = "fn";
    public const string Let = "let";
}

public static class TokenLiteralsBytesExtensions
{
    public static bool IsOperator(this byte b) =>
        b == TokenLiteralsBytes.Assign || b == TokenLiteralsBytes.Plus;

    public static bool IsDelimiter(this byte b) =>
        b == TokenLiteralsBytes.Comma
        || b == TokenLiteralsBytes.SemiColon
        || b == TokenLiteralsBytes.LeftParen
        || b == TokenLiteralsBytes.RightParen
        || b == TokenLiteralsBytes.LeftBrace
        || b == TokenLiteralsBytes.RightBrace;

    public static bool IsLetter(this byte b) =>
        (b >= 'a' && b <= 'z') || (b >= 'A' && b <= 'Z') || b == '_';

    public static bool IsDigit(this byte b) =>
        b >= '0' && b <= '9';

    public static Dictionary<string, TokenType> Keywords = new()
    {
        { TokenLiterals.Function, TokenTypes.Function },
        { TokenLiterals.Let, TokenTypes.Let },
    };

    public static TokenType LookupIdentifier(this string ident) =>
        Keywords.TryGetValue(ident, out var tokenType) ? tokenType : TokenTypes.Ident;
}
