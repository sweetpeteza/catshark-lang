namespace CatShark.CSLexer.Tests;

using CatShark.CSLexer;
using CatShark.CSTokens;

public class TokenTests
{
    [Fact]
    public void TestNextToken_OperatorsAndDelimiters()
    {
        var input = "=+(){},;";
        (string, TokenType)[] tokens =
        {
            ("=", new AssignTokenType()),
            ("+", new PlusTokenType()),
            ("(", new LeftParenTokenType()),
            (")", new RightParenTokenType()),
            ("{", new LeftBraceTokenType()),
            ("}", new RightBraceTokenType()),
            (",", new CommaTokenType()),
            (";", new SemiColonTokenType()),
            ("", new EoFTokenType())
        };

        Lexer lexer = new(input);

        foreach (var (literal, expectedType) in tokens)
        {
            var token = lexer.NextToken();
            Assert.Equal(expectedType, token.Type);
            Assert.Equal(literal, token.Literal);
        }
    }

    [Fact]
    public void TestNextToken_IdentifiersAndLiterals()
    {
        var input = """
let five = 5;
let ten = 10;
let add = fn(x, y) {
    x + y; 
}; 
let result = add(five, ten); 
!-/*5;
5 < 10 > 5;
if (5 < 10) {
    return true;
} else {
    return false;
}
10 == 10;
10 != 9;
""";

        (string, TokenType)[] tokens =
        {
            ("let", new LetTokenType()),
            ("five", new IdentTokenType()),
            ("=", new AssignTokenType()),
            ("5", new IntTokenType()),
            (";", new SemiColonTokenType()),
            ("let", new LetTokenType()),
            ("ten", new IdentTokenType()),
            ("=", new AssignTokenType()),
            ("10", new IntTokenType()),
            (";", new SemiColonTokenType()),
            ("let", new LetTokenType()),
            ("add", new IdentTokenType()),
            ("=", new AssignTokenType()),
            ("fn", new FunctionTokenType()),
            ("(", new LeftParenTokenType()),
            ("x", new IdentTokenType()),
            (",", new CommaTokenType()),
            ("y", new IdentTokenType()),
            (")", new RightParenTokenType()),
            ("{", new LeftBraceTokenType()),
            ("x", new IdentTokenType()),
            ("+", new PlusTokenType()),
            ("y", new IdentTokenType()),
            (";", new SemiColonTokenType()),
            ("}", new RightBraceTokenType()),
            (";", new SemiColonTokenType()),
            ("let", new LetTokenType()),
            ("result", new IdentTokenType()),
            ("=", new AssignTokenType()),
            ("add", new IdentTokenType()),
            ("(", new LeftParenTokenType()),
            ("five", new IdentTokenType()),
            (",", new CommaTokenType()),
            ("ten", new IdentTokenType()),
            (")", new RightParenTokenType()),
            (";", new SemiColonTokenType()),
            ("!", new BangTokenType()),
            ("-", new MinusTokenType()),
            ("/", new SlashTokenType()),
            ("*", new AsteriskTokenType()),
            ("5", new IntTokenType()),
            (";", new SemiColonTokenType()),
            ("5", new IntTokenType()),
            ("<", new LessThanTokenType()),
            ("10", new IntTokenType()),
            (">", new GreaterThanTokenType()),
            ("5", new IntTokenType()),
            (";", new SemiColonTokenType()),
            ("if", new IfTokenType()),
            ("(", new LeftParenTokenType()),
            ("5", new IntTokenType()),
            ("<", new LessThanTokenType()),
            ("10", new IntTokenType()),
            (")", new RightParenTokenType()),
            ("{", new LeftBraceTokenType()),
            ("return", new ReturnTokenType()),
            ("true", new TrueTokenType()),
            (";", new SemiColonTokenType()),
            ("}", new RightBraceTokenType()),
            ("else", new ElseTokenType()),
            ("{", new LeftBraceTokenType()),
            ("return", new ReturnTokenType()),
            ("false", new FalseTokenType()),
            (";", new SemiColonTokenType()),
            ("}", new RightBraceTokenType()),
            ("10", new IntTokenType()),
            ("==", new EqualTokenType()),
            ("10", new IntTokenType()),
            (";", new SemiColonTokenType()),
            ("10", new IntTokenType()),
            ("!=", new NotEqualTokenType()),
            ("9", new IntTokenType()),
            (";", new SemiColonTokenType()),
            ("", new EoFTokenType()),
        };

        Lexer lexer = new(input);

        int index = 0;
        foreach (var (literal, expectedType) in tokens)
        {
            index++;
            var token = lexer.NextToken();
            Assert.True(expectedType == token.Type, $"Expected {expectedType} get {token.Type} - Token {index} type mismatch");
            Assert.True(literal == token.Literal, $"Expected {literal} got {token.Literal} Token {index} literal mismatch");
        }
    }
}
