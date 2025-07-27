using CatShark.CSTokens;

namespace CatShark.CSAst;

public class LetStatement(Token token) : Statement(token), IStatement
{
}

public class Statement : IStatement
{
    private readonly Token _token;
    public Token Token => _token;
    public Identifier Name {get;set;}
    public IExpression? Value { get; set; }

    public void StatementNode(){}
    public virtual string TokenLiteral() => _token.Literal;

    public Statement(Token token)
    {
        _token = token;
    }
}

public class Expression(Token token) : IExpression
{
    public Token Token { get; } = token;

    public void ExpressionNode() => throw new NotImplementedException();
    public virtual string TokenLiteral() => Token.Literal;

}

public class Identifier(Token token) : Expression(token);
