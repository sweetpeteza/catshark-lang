using CatShark.CSTokens;

namespace CatShark.CSAst;

public class LetStatement(Token token) : Statement(token), IStatement
{
    public override string TokenLiteral()
    => TokenKeywords.Let;
}

public abstract class Statement : IStatement
{
    private readonly Token _token;
    public Token Token => _token;
    public Identifier? Name {get;set;}
    public IExpression? Value { get; set; }

    public void StatementNode(){}
    public abstract string TokenLiteral();

    public Statement(Token token)
    {
        _token = token;
    }
}

public abstract class Expression(Token token) : IExpression
{
    public Token Token { get; } = token;

    public void ExpressionNode() => throw new NotImplementedException();
    public abstract string TokenLiteral();

}

public class Identifier(Token token) : Expression(token)
{
    public override string TokenLiteral()
    => Token is IdentToken identToken ? identToken.Value : TokenLiterals.Illegal;
}

