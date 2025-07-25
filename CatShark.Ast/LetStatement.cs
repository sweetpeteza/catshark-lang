using CatShark.Tokens;

namespace CatShark.Ast;

public class LetStatement : IStatement
{
    Token Token { get; set; } = null!;
    public string Name => Token.Literal;

    public void StatementNode() => Console.WriteLine($"LetStatement: {Token.Literal}");

    public string TokenLiteral() => Token.Literal;
}

