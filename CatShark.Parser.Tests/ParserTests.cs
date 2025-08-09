#nullable enable
using CatShark.CSAst;
using CatShark.CSLexer;
using CatShark.CSTokens;

namespace CatShark.CSParser.Tests;

public class ParserTests
{
    [Fact]
    public void TestLetStatements()
    {
        var input = """
let x = 5;
let y = 10;
let foobar = 838383;

""";

        var expectedIdentifiers = new List<string> { "x", "y", "foobar" };

        var lexer = new Lexer(input);
        var parser = new Parser(lexer);
        var program = parser.ParseProgram();

        Assert.NotNull(program);
        Assert.Equal(3, program.Statements.Count);

        for (int i = 0; i < program.Statements.Count; i++)
        {
            var statement = program.Statements[i];
            Assert.IsType<LetStatement>(statement);
            CheckLetStatement(statement, expectedIdentifiers[i]);
        }
    }

    [Fact]
    public void BrokenLetStatements()
    {
        var input = """
let x 5;
let = 10;
let 838383;

""";

        var lexer = new Lexer(input);
        var parser = new Parser(lexer);
        var program = parser.ParseProgram();

        //CheckParserErrors(parser);

        Assert.True(parser.Errors.Count > 0);
        var firstError = parser.Errors[0];
        var expectedFirstError = $"Expected token {typeof(AssignToken)}, got {typeof(IntToken)}";
        Assert.Equal(expectedFirstError, firstError.Message);

        var secondError = parser.Errors[1];
        var expectedSecondError = $"Expected token {typeof(IdentToken)}, got {typeof(AssignToken)}";
        Assert.Equal(expectedSecondError, secondError.Message);

        var thirdError = parser.Errors[2];
        var expectedThirdError = $"Expected token {typeof(IdentToken)}, got {typeof(IntToken)}";
        Assert.Equal(expectedThirdError, thirdError.Message);
    }

    private void CheckParserErrors(Parser parser)
    {
        var errors = parser.Errors;
        if (errors.Count == 0)
        {
            return;
        }

        foreach (var error in errors)
        {
            Assert.True(false, $"Parser error: {error}");
        }
    }

    private void CheckLetStatement(Statement? statement, string expectedIdentifier)
    {
        Assert.IsType<LetStatement>(statement);
        if (statement is LetStatement let)
        {
            Assert.Equal("let", let?.TokenLiteral());
            Assert.Equal(expectedIdentifier, let?.Name?.TokenLiteral());
            Assert.True(let?.Token is LetToken);
        }
        else
        {
            Assert.Fail("Statement is not a LetStatement");
        }
    }
}
