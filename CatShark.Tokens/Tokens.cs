namespace CatShark.CSTokens;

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
    public static readonly TokenType Minus = new(TokenLiterals.Minus);
    public static readonly TokenType Bang = new(TokenLiterals.Bang);
    public static readonly TokenType Asterisk = new(TokenLiterals.Asterisk);
    public static readonly TokenType Slash = new(TokenLiterals.Slash);
    public static readonly TokenType LessThan = new(TokenLiterals.LessThan);
    public static readonly TokenType GreaterThan = new(TokenLiterals.GreaterThan);
    public static readonly TokenType Equal = new(TokenLiterals.Equal);
    public static readonly TokenType NotEqual = new(TokenLiterals.NotEqual);

    // delimiters
    public static readonly TokenType Comma = new(TokenLiterals.Comma);
    public static readonly TokenType SemiColon = new(TokenLiterals.SemiColon);
    public static readonly TokenType LeftParen = new(TokenLiterals.LeftParen);
    public static readonly TokenType RightParen = new(TokenLiterals.RightParen);
    public static readonly TokenType LeftBrace = new(TokenLiterals.LeftBrace);
    public static readonly TokenType RightBrace = new(TokenLiterals.RightBrace);

    // keywords
    public static readonly TokenType Function = new(TokenKeywords.Function);
    public static readonly TokenType Let = new(TokenKeywords.Let);
    public static readonly TokenType True = new(TokenKeywords.True);
    public static readonly TokenType False = new(TokenKeywords.False);
    public static readonly TokenType If = new(TokenKeywords.If);
    public static readonly TokenType Else = new(TokenKeywords.Else);
    public static readonly TokenType Return = new(TokenKeywords.Return);
}

public static class TokenLiterals
{
    public const string Illegal = "ILLEGAL";

    public const string Ident = "IDENT";
    public const string Int = "INT";

    public const string Assign = "=";
    public const string Plus = "+";
    public const string Minus = "-";
    public const string Bang = "!";
    public const string Asterisk = "*";
    public const string Slash = "/";
    public const string LessThan = "<";
    public const string GreaterThan = ">";
    public const string Equal = "==";
    public const string NotEqual = "!=";

    public const string Comma = ",";
    public const string SemiColon = ";";
    public const string LeftParen = "(";
    public const string RightParen = ")";
    public const string LeftBrace = "{";
    public const string RightBrace = "}";
}

public static class TokenKeywords
{
    public const string Function = "fn";
    public const string Let = "let";
    public const string True = "true";
    public const string False = "false";
    public const string If = "if";
    public const string Else = "else";
    public const string Return = "return";

    public static Dictionary<string, TokenType> Keywords = new()
    {
        { Function, TokenTypes.Function },
        { Let, TokenTypes.Let },
        { True, TokenTypes.True },
        { False, TokenTypes.False },
        { If, TokenTypes.If },
        { Else, TokenTypes.Else },
        { Return, TokenTypes.Return },
    };
}

public static class TokenLiteralsBytes
{
    public const int EoF = 0;
    public const byte Assign = (byte)'=';
    public const byte Plus = (byte)'+';
    public const byte Minus = (byte)'-';
    public const byte Bang = (byte)'!';
    public const byte Asterisk = (byte)'*';
    public const byte Slash = (byte)'/';
    public const byte LessThan = (byte)'<';
    public const byte GreaterThan = (byte)'>';
    public const byte Comma = (byte)',';
    public const byte SemiColon = (byte)';';
    public const byte LeftParen = (byte)'(';
    public const byte RightParen = (byte)')';
    public const byte LeftBrace = (byte)'{';
    public const byte RightBrace = (byte)'}';
}

public static class TokenLiteralsBytesExtensions
{
    public static bool IsOperator(this byte b) =>
        new[]
        {
            TokenLiteralsBytes.Minus,
            TokenLiteralsBytes.Bang,
            TokenLiteralsBytes.Asterisk,
            TokenLiteralsBytes.Slash,
            TokenLiteralsBytes.LessThan,
            TokenLiteralsBytes.GreaterThan,
        }.Contains(b);

    public static bool IsDelimiter(this byte b) =>
        new[]
        {
            TokenLiteralsBytes.Comma,
            TokenLiteralsBytes.SemiColon,
            TokenLiteralsBytes.LeftParen,
            TokenLiteralsBytes.RightParen,
            TokenLiteralsBytes.LeftBrace,
            TokenLiteralsBytes.RightBrace,
        }.Contains(b);

    public static bool IsLetter(this byte b) =>
        (b >= 'a' && b <= 'z') || (b >= 'A' && b <= 'Z') || b == '_';

    public static bool IsDigit(this byte b) => b >= '0' && b <= '9';

    public static TokenType LookupIdentifier(this string ident) =>
        TokenKeywords.Keywords.TryGetValue(ident, out var tokenType) ? tokenType : TokenTypes.Ident;

    public static Token ToToken(this string literal, TokenType tokenType) =>
        new Token(literal, tokenType);

    public static Token ToToken(this byte literal, TokenType tokenType) =>
        new Token(((char)literal).ToString(), tokenType);
}
