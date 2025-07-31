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

    private void CheckParserErrors(Parser parser)
    {
        var errors = parser.Errors;
        if (errors.Count == 0)
        {
            return;
        }

        foreach (var error in errors)
        {
            Console.WriteLine($"Parser error: {error}");
        }

        Assert.NotEmpty(errors);
    }

    private void CheckLetStatement(Statement statement, string expectedIdentifier)
    {
        Assert.IsType<LetStatement>(statement);
        var letStatement = (LetStatement)statement;
        Assert.Equal("let", letStatement.TokenLiteral());
        Assert.Equal(letStatement.Name.TokenLiteral(), expectedIdentifier);
        Assert.True(letStatement.Token.Type == TokenTypes.Let);
    }
}
