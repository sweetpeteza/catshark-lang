using CatShark.Lexer;
using CatShark.Tokens;

namespace CatShark.CSRepl;

public static class Repl
{
    private const string Prompt = "🦈: ";

    public static void Start(TextWriter output)
    {
        string? line;
        while (true)
        {
            output.Write(Prompt);
            output.Flush(); // make sure the prompt shows immediately

            line = Console.ReadLine();
            if (line == null)
            {
                return;
            }

            var lexer = new TokenLexer(line);
            Token token;
            do
            {
                token = lexer.NextToken();
                output.WriteLine(token.ToString());
            } while (token.Type != TokenTypes.EoF);
        }
    }
}
