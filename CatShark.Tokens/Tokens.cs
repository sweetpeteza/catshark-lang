namespace CatShark.CSTokens;

public abstract record Token;

public record EoFToken: Token;
public record IllegalToken: Token;

public record IdentToken(string Value): Token;
public record IntToken(int Value): Token;

public record AssignToken: Token;
public record PlusToken: Token;
public record MinusToken: Token;
public record BangToken: Token;
public record AsteriskToken: Token;
public record SlashToken: Token;
public record LessThanToken: Token;
public record GreaterThanToken: Token;
public record EqualToken: Token;
public record NotEqualToken: Token;

public record CommaToken: Token;
public record SemiColonToken: Token;
public record LeftParenToken: Token;
public record RightParenToken: Token;
public record LeftBraceToken: Token;
public record RightBraceToken: Token;
public record FunctionToken: Token;

public record LetToken: Token;
public record TrueToken: Token;
public record FalseToken: Token;
public record IfToken: Token;
public record ElseToken: Token;
public record ReturnToken: Token;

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

    public static Dictionary<string, Token> Keywords = new()
    {
        { Function, new FunctionToken() },
        { Let, new LetToken() },
        { True, new TrueToken() },
        { False, new FalseToken() },
        { If, new IfToken() },
        { Else, new ElseToken() },
        { Return, new ReturnToken() },
    };
}

public static class TokenLiteralsBytes
{
    public const byte EoF = (byte)'\0';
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

    public static Token LookupIdentifier(this string ident) =>
        TokenKeywords.Keywords.TryGetValue(ident, out var tokenType) ? tokenType : new IdentToken(ident);
}
