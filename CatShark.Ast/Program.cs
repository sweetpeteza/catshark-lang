namespace CatShark.Ast;

public class Program
{
    public List<IStatement> Statements { get; set; } = [];

    public string TokenLiteral()
    {
        return Statements.Count > 0 ? Statements[0].Node.TokenLiteral() : "";
    }
}
