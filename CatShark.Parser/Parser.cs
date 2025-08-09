using CatShark.CSAst;
using CatShark.CSLexer;
using CatShark.CSTokens;

namespace CatShark.CSParser;

public class Parser
{
    private readonly Lexer _lexer;
    public Token CurrentToken { get; private set; }
    public Token PeekToken { get; private set; }

    public List<ParserError> Errors { get; internal set; } = [];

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

        do
        {
            var statement = ParseStatement();
            if (statement != null)
            {
                program.Statements.Add(statement);
            }
            NextToken();
        } while (CurrentToken is not EoFToken);

        return program;
    }

    private Statement? ParseStatement()
    {
        // NOTE: book uses a switch statement but because we are using static records for the types switch won't compile
        if (CurrentToken is LetToken)
        {
            return ParseLetStatement();
        }

        return null;
    }

    private LetStatement? ParseLetStatement()
    {
        var statement = new LetStatement(CurrentToken);

        if (!ExpectPeek<IdentToken>())
        {
            return statement;
        }

        statement.Name = new Identifier(CurrentToken);

        if (!ExpectPeek<AssignToken>())
        {
            return statement;
        }

        // TODO // Parse the value expression here

        while (CurrentToken is not SemiColonToken)
        {
            NextToken();
        }

        return statement;
    }

    private bool ExpectPeek<TToken>() where TToken : Token
    {
        if (PeekToken is TToken)
        {
            NextToken();
            return true;
        }
        else
        {
            PeekError<TToken>();
            return false;
        }
    }

    private void PeekError<TToken>() where TToken : Token => Errors.Add(new ParserError($"Expected token {typeof(TToken)}, got {PeekToken.GetType()}", PeekToken));
}

public record ParserError(string Message, Token Token);
