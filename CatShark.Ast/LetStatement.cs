using CatShark.CSTokens;

namespace CatShark.CSAst;

public class LetStatement(Token token) : Statement(token), IStatement
{
    public override IExpression? Value { get; set; }

    public override void StatementNode() => throw new NotImplementedException();
    public override string TokenLiteral() => throw new NotImplementedException();
}

public abstract class Statement(Token token) : IStatement
{
    public Token Token { get; } = token;
    public virtual string Identifier => Token.Literal;
    public abstract IExpression? Value { get; set; }

    public abstract void StatementNode();
    public abstract string TokenLiteral();
}

public abstract class Expression(Token token) : IExpression
{
    public Token Token { get; } = token;

    public void ExpressionNode() => throw new NotImplementedException();
    public virtual string TokenLiteral() => Token.Literal;

}

public class Identifier(Token token) : Expression(token);
