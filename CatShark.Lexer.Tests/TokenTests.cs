namespace CatShark.Lexer.Tests;

using CatShark.Lexer;
using CatShark.Tokens;

public class TokenTests
{
    [Fact]
    public void TestNextToken()
    {
        var input = "=+(){},;";
        Dictionary<string, TokenType> tokens = new()
        {
            { "=", TokenTypes.ASSIGN },
            { "+", TokenTypes.PLUS },
            { "(", TokenTypes.LPAREN },
            { ")", TokenTypes.RPAREN },
            { "{", TokenTypes.LBRACE },
            { "}", TokenTypes.RBRACE },
            { ",", TokenTypes.COMMA },
            { ";", TokenTypes.SEMICOLON },
            { "", TokenTypes.EOF },
        };

        TokenLexer lexer = new(input);

        foreach (var (literal, expectedType) in tokens)
        {
            var token = lexer.NextToken();
            Assert.Equal(expectedType, token.Type);
            Assert.Equal(literal, token.Literal);
        }
    }
}
