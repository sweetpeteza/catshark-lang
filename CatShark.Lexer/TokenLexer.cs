namespace CatShark.Lexer;

using CatShark.Common;
using CatShark.Tokens;
using static System.String;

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
                    token = literal!.ToToken(TokenTypes.Equal);
                }
                else
                {
                    token = CurrentChar.ToToken(TokenTypes.Assign);
                }
                break;
            }
            case TokenLiteralsBytes.Plus:
                token = CurrentChar.ToToken(TokenTypes.Plus);
                break;
            case TokenLiteralsBytes.Minus:
                token = CurrentChar.ToToken(TokenTypes.Minus);
                break;
            case TokenLiteralsBytes.Bang:
            {
                if (PeekChar() == TokenLiteralsBytes.Assign)
                {
                    var temp = CurrentChar; // save current char
                    ReadChar(); // consume the second '='
                    var literal = Join("", new[] { (char)temp, (char)CurrentChar });
                    token = literal.ToToken(TokenTypes.NotEqual);
                }
                else
                {
                    token = CurrentChar.ToToken(TokenTypes.Bang);
                }
                break;
            }
            case TokenLiteralsBytes.Slash:
                token = CurrentChar.ToToken(TokenTypes.Slash);
                break;
            case TokenLiteralsBytes.Asterisk:
                token = CurrentChar.ToToken(TokenTypes.Asterisk);
                break;
            case TokenLiteralsBytes.LessThan:
                token = CurrentChar.ToToken(TokenTypes.LessThan);
                break;
            case TokenLiteralsBytes.GreaterThan:
                token = CurrentChar.ToToken(TokenTypes.GreaterThan);
                break;
            case TokenLiteralsBytes.LeftParen:
                token = CurrentChar.ToToken(TokenTypes.LeftParen);
                break;
            case TokenLiteralsBytes.RightParen:
                token = CurrentChar.ToToken(TokenTypes.RightParen);
                break;
            case TokenLiteralsBytes.LeftBrace:
                token = CurrentChar.ToToken(TokenTypes.LeftBrace);
                break;
            case TokenLiteralsBytes.RightBrace:
                token = CurrentChar.ToToken(TokenTypes.RightBrace);
                break;
            case TokenLiteralsBytes.Comma:
                token = CurrentChar.ToToken(TokenTypes.Comma);
                break;
            case TokenLiteralsBytes.SemiColon:
                token = CurrentChar.ToToken(TokenTypes.SemiColon);
                break;
            case 0: // EOF
                return new Token("", TokenTypes.EoF);
            default:
                {
                    if (CurrentChar.IsLetter())
                    {
                        var literal = ReadIdentifier();
                        var tokenType = literal.LookupIdentifier();

                        return literal.ToToken(tokenType);
                    }
                    else if (CurrentChar.IsDigit())
                    {
                        var literal = ReadNumber();
                        var tokenType = TokenTypes.Int;

                        return literal.ToToken(tokenType);
                    }
                    else
                    {
                        token = CurrentChar.ToToken(TokenTypes.Illegal);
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
