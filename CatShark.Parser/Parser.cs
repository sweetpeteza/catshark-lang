using CatShark.CSTokens;
using CatShark.CSLexer;
using CatShark.CSAst;

namespace CatShark.CSParser;

public class Parser
{
    private readonly Lexer _lexer;
    public Token CurrentToken { get; private set; }
    public Token PeekToken { get; private set; }

    public Parser(Lexer lexer)
    {
        _lexer = lexer;
        CurrentToken = _lexer.NextToken();
        PeekToken = _lexer.NextToken();
    }

    public void NextToken()
    {
        CurrentToken = PeekToken;
        PeekToken = _lexer.NextToken();
    }

    public ProgramNode ParseProgram()
    {
        ProgramNode program = new();

        return program;
    }
}
