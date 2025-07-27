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

    public ProgramNode? ParseProgram()
    {
        ProgramNode program = new();

        program.Statements = [];

        do {
            var statement = ParseStatement();
            if (statement != null)
            {
                program.Statements.Add(statement);
            }
            NextToken();
        }
        while (CurrentToken.Type != TokenTypes.EoF);

        return program;
    }

    private Statement? ParseStatement()
    {
        // NOTE: book uses a switch statement but because we are using static records for the types switch won't compile
        if (CurrentToken.Type == TokenTypes.Let)
        {
            return ParseLetStatement();
        }

        return null;
    }

    private LetStatement? ParseLetStatement()
    {
        var statement = new LetStatement(CurrentToken);

        if (!ExpectPeek(TokenTypes.Ident))
        {
            return statement; // or throw an error
        }

        statement.Name = new Identifier(CurrentToken);

        if (!ExpectPeek(TokenTypes.Assign))
        {
            return null;
        }

        // TODO // Parse the value expression here

        while (CurrentToken.Type != TokenTypes.SemiColon)
        {
            NextToken();
        }

        return statement;
    }

    private bool ExpectPeek(TokenType type)
    {
        if (PeekToken.Type == type)
        {
            NextToken();
            return true;
        }
        else
        {
            // Handle error: unexpected token
            return false;
        }
    }
}
