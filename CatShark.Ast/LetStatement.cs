using CatShark.CSTokens;

namespace CatShark.CSAst;

public class LetStatement(Token token) : Statement(token), IStatement
{
    public override IExpression? Value { get; set; }

    public override void StatementNode() => throw new NotImplementedException();
}

public abstract class Statement(Token token) : IStatement
{
    public Token Token { get; } = token;
    public virtual string Identifier => token.Literal;
    public abstract IExpression? Value { get; set; }

    public abstract void StatementNode();
    public virtual string TokenLiteral() => token.Literal;
}

public class Expression(Token token) : IExpression
{
    public Token Token { get; } = token;

    public void ExpressionNode() => throw new NotImplementedException();
    public virtual string TokenLiteral() => Token.Literal;

}

public class Identifier(Token token) : Expression(token);
