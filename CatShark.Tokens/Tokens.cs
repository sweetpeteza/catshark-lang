namespace CatShark.CSTokens;

public record TokenType(string Value);

public record Token(string Literal, TokenType Type);

public record EoFTokenType(): TokenType("");
public record IllegalTokenType(): TokenType(TokenLiterals.Illegal);

public record IdentTokenType(): TokenType(TokenLiterals.Ident);
public record IntTokenType(): TokenType(TokenLiterals.Int);

public record AssignTokenType(): TokenType(TokenLiterals.Assign);
public record PlusTokenType(): TokenType(TokenLiterals.Plus);
public record MinusTokenType(): TokenType(TokenLiterals.Minus);
public record BangTokenType(): TokenType(TokenLiterals.Bang);
public record AsteriskTokenType(): TokenType(TokenLiterals.Asterisk);
public record SlashTokenType(): TokenType(TokenLiterals.Slash);
public record LessThanTokenType(): TokenType(TokenLiterals.LessThan);
public record GreaterThanTokenType(): TokenType(TokenLiterals.GreaterThan);
public record EqualTokenType(): TokenType(TokenLiterals.Equal);
public record NotEqualTokenType(): TokenType(TokenLiterals.NotEqual);

public record CommaTokenType(): TokenType(TokenLiterals.Comma);
public record SemiColonTokenType(): TokenType(TokenLiterals.SemiColon);
public record LeftParenTokenType(): TokenType(TokenLiterals.LeftParen);
public record RightParenTokenType(): TokenType(TokenLiterals.RightParen);
public record LeftBraceTokenType(): TokenType(TokenLiterals.LeftBrace);
public record RightBraceTokenType(): TokenType(TokenLiterals.RightBrace);
public record FunctionTokenType(): TokenType(TokenKeywords.Function);

public record LetTokenType(): TokenType(TokenKeywords.Let);
public record TrueTokenType(): TokenType(TokenKeywords.True);
public record FalseTokenType(): TokenType(TokenKeywords.False);
public record IfTokenType(): TokenType(TokenKeywords.If);
public record ElseTokenType(): TokenType(TokenKeywords.Else);
public record ReturnTokenType(): TokenType(TokenKeywords.Return);


public static class TokenTypes
{
    // special tokens
    public static readonly TokenType EoF = new EoFTokenType();
    public static readonly TokenType Illegal = new IllegalTokenType();

    // identifiers + literals
    public static readonly TokenType Ident = new IdentTokenType();
    public static readonly TokenType Int = new IntTokenType();

    // operators
    public static readonly TokenType Assign = new AssignTokenType();
    public static readonly TokenType Plus = new PlusTokenType();
    public static readonly TokenType Minus = new MinusTokenType();
    public static readonly TokenType Bang = new BangTokenType();
    public static readonly TokenType Asterisk = new AsteriskTokenType();
    public static readonly TokenType Slash = new SlashTokenType();
    public static readonly TokenType LessThan = new LessThanTokenType();
    public static readonly TokenType GreaterThan = new GreaterThanTokenType();
    public static readonly TokenType Equal = new EqualTokenType();
    public static readonly TokenType NotEqual = new NotEqualTokenType();

    // delimiters
    public static readonly TokenType Comma = new CommaTokenType();
    public static readonly TokenType SemiColon = new SemiColonTokenType();
    public static readonly TokenType LeftParen = new LeftParenTokenType();
    public static readonly TokenType RightParen = new RightParenTokenType();
    public static readonly TokenType LeftBrace = new LeftBraceTokenType();
    public static readonly TokenType RightBrace = new RightBraceTokenType();

    // keywords
    public static readonly TokenType Function = new FunctionTokenType();
    public static readonly TokenType Let = new LetTokenType();
    public static readonly TokenType True = new TrueTokenType();
    public static readonly TokenType False = new FalseTokenType();
    public static readonly TokenType If = new IfTokenType();
    public static readonly TokenType Else = new ElseTokenType();
    public static readonly TokenType Return = new ReturnTokenType();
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
        { Function, new FunctionTokenType() },
        { Let, new LetTokenType() },
        { True, new TrueTokenType() },
        { False, new FalseTokenType() },
        { If, new IfTokenType() },
        { Else, new ElseTokenType() },
        { Return, new ReturnTokenType() },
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
