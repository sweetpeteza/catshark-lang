namespace CatShark.CSLexer;

using CatShark.CSTokens;
using static System.String;

public class Lexer
{
    public string Input { get; init; }
    public int Position { get; internal set; } = 0; // current position in input (points to current char)
    public int ReadPosition { get; set; } // current reading position in input (after current char)

    public byte CurrentChar { get; internal set; }

    public Lexer(string input)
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
        Token token;
        SkipWhitespace();
        switch (CurrentChar)
        {
            case TokenLiteralsBytes.Assign:
            {
                if (PeekChar() == TokenLiteralsBytes.Assign)
                {
                    var temp = CurrentChar; // save current char
                    ReadChar(); // consume the second '='
                    var literal = Join("", new[] { (char)temp, (char)CurrentChar });
                    token = new EqualToken();
                }
                else
                {
                    token = new AssignToken();
                }
                break;
            }
            case TokenLiteralsBytes.Plus:
                token = new PlusToken();
                break;
            case TokenLiteralsBytes.Minus:
                token = new MinusToken();
                break;
            case TokenLiteralsBytes.Bang:
            {
                if (PeekChar() == TokenLiteralsBytes.Assign)
                {
                    var temp = CurrentChar; // save current char
                    ReadChar(); // consume the second '='
                    var literal = Join("", new[] { (char)temp, (char)CurrentChar });
                    token = new NotEqualToken();
                }
                else
                {
                    token = new BangToken();
                }
                break;
            }
            case TokenLiteralsBytes.Slash:
                token = new SlashToken();
                break;
            case TokenLiteralsBytes.Asterisk:
                token = new AsteriskToken();
                break;
            case TokenLiteralsBytes.LessThan:
                token = new LessThanToken();
                break;
            case TokenLiteralsBytes.GreaterThan:
                token = new GreaterThanToken();
                break;
            case TokenLiteralsBytes.LeftParen:
                token = new LeftParenToken();
                break;
            case TokenLiteralsBytes.RightParen:
                token = new RightParenToken();
                break;
            case TokenLiteralsBytes.LeftBrace:
                token = new LeftBraceToken();
                break;
            case TokenLiteralsBytes.RightBrace:
                token = new RightBraceToken();
                break;
            case TokenLiteralsBytes.Comma:
                token = new CommaToken();
                break;
            case TokenLiteralsBytes.SemiColon:
                token = new SemiColonToken();
                break;
            case 0: // EOF
                return new EoFToken();
            default:
                {
                    if (CurrentChar.IsLetter())
                    {
                        var literal = ReadIdentifier();
                        return literal.LookupIdentifier();
                    }
                    else if (CurrentChar.IsDigit())
                    {
                        var literal = ReadNumber();
                        return new IntToken(int.Parse(literal));
                    }
                    else
                    {
                        token = new IllegalToken();
                    }
                }
                break;
        }

        ReadChar();
        return token;
    }

    private byte PeekChar()
    {
        if (ReadPosition >= Input.Length)
        {
            return TokenLiteralsBytes.EoF; // EOF
        }

        return (byte)Input[ReadPosition];
    }

    private string ReadIdentifier()
    {
        var startPosition = Position;
        while (CurrentChar.IsLetter())
        {
            ReadChar();
        }
        return Input[startPosition..Position];
    }

    private string ReadNumber()
    {
        var startPosition = Position;
        while (CurrentChar.IsDigit())
        {
            ReadChar();
        }
        return Input[startPosition..Position];
    }

    private void SkipWhitespace()
    {
        while (CurrentChar is (byte)' ' or (byte)'\t' or (byte)'\n' or (byte)'\r')
        {
            ReadChar();
        }
    }
}
