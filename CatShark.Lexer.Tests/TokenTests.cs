namespace CatShark.CSLexer.Tests;

using CatShark.CSLexer;
using CatShark.CSTokens;

public class TokenTests
{
    [Fact]
    public void TestNextToken_OperatorsAndDelimiters()
    {
        var input = "=+(){},;";
        (string, Token)[] tokens =
        {
            ("=", new AssignToken()),
            ("+", new PlusToken()),
            ("(", new LeftParenToken()),
            (")", new RightParenToken()),
            ("{", new LeftBraceToken()),
            ("}", new RightBraceToken()),
            (",", new CommaToken()),
            (";", new SemiColonToken()),
            ("", new EoFToken()),
        };

        Lexer lexer = new(input);

        foreach (var (literal, expectedToken) in tokens)
        {
            var token = lexer.NextToken();
            Assert.Equal(token, expectedToken);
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

        (string, Token)[] tokens =
        {
            ("let", new LetToken()),
            ("five", new IdentToken("five")),
            ("=", new AssignToken()),
            ("5", new IntToken(5)),
            (";", new SemiColonToken()),
            ("let", new LetToken()),
            ("ten", new IdentToken("ten")),
            ("=", new AssignToken()),
            ("10", new IntToken(10)),
            (";", new SemiColonToken()),
            ("let", new LetToken()),
            ("add", new IdentToken("add")),
            ("=", new AssignToken()),
            ("fn", new FunctionToken()),
            ("(", new LeftParenToken()),
            ("x", new IdentToken("x")),
            (",", new CommaToken()),
            ("y", new IdentToken("y")),
            (")", new RightParenToken()),
            ("{", new LeftBraceToken()),
            ("x", new IdentToken("x")),
            ("+", new PlusToken()),
            ("y", new IdentToken("y")),
            (";", new SemiColonToken()),
            ("}", new RightBraceToken()),
            (";", new SemiColonToken()),
            ("let", new LetToken()),
            ("result", new IdentToken("result")),
            ("=", new AssignToken()),
            ("add", new IdentToken("add")),
            ("(", new LeftParenToken()),
            ("five", new IdentToken("five")),
            (",", new CommaToken()),
            ("ten", new IdentToken("ten")),
            (")", new RightParenToken()),
            (";", new SemiColonToken()),
            ("!", new BangToken()),
            ("-", new MinusToken()),
            ("/", new SlashToken()),
            ("*", new AsteriskToken()),
            ("5", new IntToken(5)),
            (";", new SemiColonToken()),
            ("5", new IntToken(5)),
            ("<", new LessThanToken()),
            ("10", new IntToken(10)),
            (">", new GreaterThanToken()),
            ("5", new IntToken(5)),
            (";", new SemiColonToken()),
            ("if", new IfToken()),
            ("(", new LeftParenToken()),
            ("5", new IntToken(5)),
            ("<", new LessThanToken()),
            ("10", new IntToken(10)),
            (")", new RightParenToken()),
            ("{", new LeftBraceToken()),
            ("return", new ReturnToken()),
            ("true", new TrueToken()),
            (";", new SemiColonToken()),
            ("}", new RightBraceToken()),
            ("else", new ElseToken()),
            ("{", new LeftBraceToken()),
            ("return", new ReturnToken()),
            ("false", new FalseToken()),
            (";", new SemiColonToken()),
            ("}", new RightBraceToken()),
            ("10", new IntToken(10)),
            ("==", new EqualToken()),
            ("10", new IntToken(10)),
            (";", new SemiColonToken()),
            ("10", new IntToken(10)),
            ("!=", new NotEqualToken()),
            ("9", new IntToken(9)),
            (";", new SemiColonToken()),
            ("", new EoFToken()),
        };

        Lexer lexer = new(input);

        int index = 0;
        foreach (var (literal, expectedToken) in tokens)
        {
            index++;
            var token = lexer.NextToken();
            Assert.True(expectedToken == token, $"Token {index} mismatch");

            if (token is IdentToken identToken)
            {
                Assert.True(
                    literal == identToken.Value,
                    $"Expected {literal} got {identToken.Value} Token {index} literal mismatch"
                );
            }
            else if (token is IntToken intToken)
            {
                Assert.True(
                    int.Parse(literal) == intToken.Value,
                    $"Expected {literal} got {intToken.Value} Token {index} literal mismatch"
                );
            }
        }
    }
}
