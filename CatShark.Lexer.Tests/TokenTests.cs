namespace CatShark.Lexer.Tests;

using CatShark.Lexer;
using CatShark.Tokens;

public class TokenTests
{
    [Fact]
    public void TestNextToken_OperatorsAndDelimiters()
    {
        var input = "=+(){},;";
        (string, TokenType)[] tokens =
        [
            ("=", TokenTypes.Assign),
            ("+", TokenTypes.Plus),
            ("(", TokenTypes.LeftParen),
            (")", TokenTypes.RightParen),
            ("{", TokenTypes.LeftBrace),
            ("}", TokenTypes.RightBrace),
            (",", TokenTypes.Comma),
            (";", TokenTypes.SemiColon),
            ("", TokenTypes.EoF),
        ];

        TokenLexer lexer = new(input);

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
""";

        (string, TokenType)[] tokens =
        {
            ("let", TokenTypes.Let),
            ("five", TokenTypes.Ident),
            ("=", TokenTypes.Assign),
            ("5", TokenTypes.Int),
            (";", TokenTypes.SemiColon),
            ("let", TokenTypes.Let),
            ("ten", TokenTypes.Ident),
            ("=", TokenTypes.Assign),
            ("10", TokenTypes.Int),
            (";", TokenTypes.SemiColon),
            ("let", TokenTypes.Let),
            ("add", TokenTypes.Ident),
            ("=", TokenTypes.Assign),
            ("fn", TokenTypes.Function),
            ("(", TokenTypes.LeftParen),
            ("x", TokenTypes.Ident),
            (",", TokenTypes.Comma),
            ("y", TokenTypes.Ident),
            (")", TokenTypes.RightParen),
            ("{", TokenTypes.LeftBrace),
            ("x", TokenTypes.Ident),
            ("+", TokenTypes.Plus),
            ("y", TokenTypes.Ident),
            (";", TokenTypes.SemiColon),
            ("}", TokenTypes.RightBrace),
            (";", TokenTypes.SemiColon),
            ("let", TokenTypes.Let),
            ("result", TokenTypes.Ident),
            ("=", TokenTypes.Assign),
            ("add", TokenTypes.Ident),
            ("(", TokenTypes.LeftParen),
            ("five", TokenTypes.Ident),
            (",", TokenTypes.Comma),
            ("ten", TokenTypes.Ident),
            (")", TokenTypes.RightParen),
            (";", TokenTypes.SemiColon),
            ("", TokenTypes.EoF),
        };

        TokenLexer lexer = new(input);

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
