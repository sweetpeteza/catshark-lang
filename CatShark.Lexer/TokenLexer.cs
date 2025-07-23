namespace CatShark.Lexer;

using CatShark.Tokens;

public class TokenLexer
{
    public string Input { get; init; }
    public int Position { get; internal set; } = 0; // current position in input (points to current char)
    public int ReadPosition { get; set; } // current reading position in input (after current char)

    public byte CurrentChar { get; internal set; }

    public TokenLexer(string input)
    {
        Input = input;
        ReadChar();
    }

    public void ReadChar()
    {
        if (ReadPosition >= Input.Length)
        {
            CurrentChar = 0; // EOF
        }
        else
        {
            CurrentChar = (byte)Input[ReadPosition];
        }

        Position = ReadPosition;
        ReadPosition++;
    }

    public Token NextToken()
    {
        var token = CurrentChar switch
        {
            (byte)'=' => new Token("=", TokenTypes.ASSIGN),
            (byte)'+' => new Token("+", TokenTypes.PLUS),
            (byte)'(' => new Token("(", TokenTypes.LPAREN),
            (byte)')' => new Token(")", TokenTypes.RPAREN),
            (byte)'{' => new Token("{", TokenTypes.LBRACE),
            (byte)'}' => new Token("}", TokenTypes.RBRACE),
            (byte)',' => new Token(",", TokenTypes.COMMA),
            (byte)';' => new Tokens.Token(";", TokenTypes.SEMICOLON),
            _ => new Token("", TokenTypes.EOF),
        };

        ReadChar();
        return token;
    }
}
