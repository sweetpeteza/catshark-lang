namespace CatShark.CSAst;

public class ProgramNode : INode
{
    public List<IStatement> Statements { get; set; } = [];

    public string TokenLiteral() =>
        Statements.Count > 0 ? Statements.First().TokenLiteral() : string.Empty;
}
