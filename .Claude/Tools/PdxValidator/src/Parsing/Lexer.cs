using System.Text;

namespace PdxValidator.Parsing;

public enum TokenKind { Word, String, Operator, Open, Close, Eof }

public readonly record struct Token(TokenKind Kind, string Text, int Line);

/// <summary>Tokenizer for Clausewitz script text.</summary>
public sealed class Lexer
{
    private readonly string _src;
    private int _pos;
    private int _line = 1;
    private readonly Action<int, string> _error;

    public Lexer(string src, Action<int, string> error)
    {
        _src = src;
        _error = error;
    }

    private static bool IsWordTerminator(char c) =>
        char.IsWhiteSpace(c) || c is '{' or '}' or '=' or '<' or '>' or '!' or '#' or '"';

    public Token Next()
    {
        while (true)
        {
            if (_pos >= _src.Length) return new Token(TokenKind.Eof, "", _line);
            char c = _src[_pos];
            if (c == '\n') { _line++; _pos++; continue; }
            if (char.IsWhiteSpace(c) || c == '﻿') { _pos++; continue; }
            if (c == '#')
            {
                while (_pos < _src.Length && _src[_pos] != '\n') _pos++;
                continue;
            }
            break;
        }

        char ch = _src[_pos];
        int line = _line;
        switch (ch)
        {
            case '{': _pos++; return new Token(TokenKind.Open, "{", line);
            case '}': _pos++; return new Token(TokenKind.Close, "}", line);
            case '=':
                _pos++;
                if (Peek('=')) { _pos++; return new Token(TokenKind.Operator, "==", line); }
                return new Token(TokenKind.Operator, "=", line);
            case '<':
            case '>':
                _pos++;
                if (Peek('=')) { _pos++; return new Token(TokenKind.Operator, ch + "=", line); }
                return new Token(TokenKind.Operator, ch.ToString(), line);
            case '!':
                _pos++;
                if (Peek('=')) { _pos++; return new Token(TokenKind.Operator, "!=", line); }
                _error(line, "Stray '!' character");
                return Next();
            case '?':
                if (_pos + 1 < _src.Length && _src[_pos + 1] == '=')
                {
                    _pos += 2;
                    return new Token(TokenKind.Operator, "?=", line);
                }
                break;
            case '"':
                return ReadString(line);
        }

        var sb = new StringBuilder();
        while (_pos < _src.Length && !IsWordTerminator(_src[_pos]))
        {
            sb.Append(_src[_pos]);
            _pos++;
        }
        return new Token(TokenKind.Word, sb.ToString(), line);
    }

    private bool Peek(char c) => _pos < _src.Length && _src[_pos] == c;

    private Token ReadString(int line)
    {
        _pos++; // opening quote
        var sb = new StringBuilder();
        while (_pos < _src.Length)
        {
            char c = _src[_pos];
            if (c == '\\' && _pos + 1 < _src.Length && _src[_pos + 1] == '"')
            {
                sb.Append('"');
                _pos += 2;
                continue;
            }
            if (c == '"') { _pos++; return new Token(TokenKind.String, sb.ToString(), line); }
            if (c == '\n')
            {
                // Clausewitz tolerates multi-line strings, but a newline inside a quoted
                // value is almost always a missing closing quote.
                _line++;
                if (sb.Length > 400)
                {
                    _error(line, "Unterminated string (no closing quote)");
                    return new Token(TokenKind.String, sb.ToString(), line);
                }
            }
            sb.Append(c);
            _pos++;
        }
        _error(line, "Unterminated string at end of file");
        return new Token(TokenKind.String, sb.ToString(), line);
    }
}
