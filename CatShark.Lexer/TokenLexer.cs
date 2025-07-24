namespace CatShark.Lexer;

using CatShark.Common;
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
        Token token;
        SkipWhitespace();
        switch (CurrentChar)
        {
            case TokenLiteralsBytes.Assign:
                token = new Token(TokenLiterals.Assign, TokenTypes.Assign);
                break;
            case TokenLiteralsBytes.Plus:
                token = new Token(TokenLiterals.Plus, TokenTypes.Plus);
                break;
            case TokenLiteralsBytes.LeftParen:
                token = new Token(TokenLiterals.LeftParen, TokenTypes.LeftParen);
                break;
            case TokenLiteralsBytes.RightParen:
                token = new Token(TokenLiterals.RightParen, TokenTypes.RightParen);
                break;
            case TokenLiteralsBytes.LeftBrace:
                token = new Token(TokenLiterals.LeftBrace, TokenTypes.LeftBrace);
                break;
            case TokenLiteralsBytes.RightBrace:
                token = new Token(TokenLiterals.RightBrace, TokenTypes.RightBrace);
                break;
            case TokenLiteralsBytes.Comma:
                token = new Token(TokenLiterals.Comma, TokenTypes.Comma);
                break;
            case TokenLiteralsBytes.SemiColon:
                token = new Token(TokenLiterals.SemiColon, TokenTypes.SemiColon);
                break;
            case 0: // EOF
                return new Token("", TokenTypes.EoF);
            default:
                {
                    if (CurrentChar.IsLetter())
                    {
                        var literal = ReadIdentifier();
                        var tokenType = literal.LookupIdentifier();

                        return new Token(literal, tokenType);
                    }
                    else if (CurrentChar.IsDigit())
                    {
                        var literal = ReadNumber();
                        var tokenType = TokenTypes.Int;
                        return new Token(literal, tokenType);
                    }
                    else
                    {
                        token = new Token(TokenLiterals.Illegal, TokenTypes.Illegal);
                    }
                }
                break;
        }
        ReadChar();
        return token;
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
