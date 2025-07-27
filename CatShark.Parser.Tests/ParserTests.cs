using CatShark.CSLexer;
using CatShark.CSAst;
using CatShark.CSTokens;

namespace CatShark.CSParser.Tests;

public class ParserTests
{
    [Fact]
    public void TestLetStatements()
    {
var input =
"""
let x = 5;
let y = 10;
let foobar = 838383;

""";

        var lexer = new Lexer(input);
        var parser = new Parser(lexer);
        var program = parser.ParseProgram();

        Assert.NotNull(program);
        Assert.Equal(3, program.Statements.Count);

        var letStatement1 = program.Statements[0] as LetStatement;
        Assert.NotNull(letStatement1);
        AssertLetStatement(letStatement1, "x", 5);

        var letStatement2 = program.Statements[1] as LetStatement;
        Assert.NotNull(letStatement2);
        AssertLetStatement(letStatement2, "y", 10);

        var letStatement3 = program.Statements[2] as LetStatement;
        Assert.NotNull(letStatement3);
        AssertLetStatement(letStatement3, "foobar", 838383);
        
    }

    private void AssertLetStatement<T>(LetStatement statement, string expectedName, T  expectedValue)
    {
        Assert.NotNull(statement);
        Assert.Equal(expectedName, statement.Literal);
        Assert.Equal(expectedValue, statement.Value);
    }

}
