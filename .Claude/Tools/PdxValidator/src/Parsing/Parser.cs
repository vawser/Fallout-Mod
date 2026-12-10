namespace PdxValidator.Parsing;

public sealed record ParseError(int Line, string Message);

/// <summary>Recursive-descent parser producing a list of root nodes.</summary>
public sealed class Parser
{
    private readonly Lexer _lexer;
    private readonly SourceFile _file;
    private readonly List<ParseError> _errors;
    private Token _tok;
    private Token? _peeked;

    private Parser(SourceFile file, string text, List<ParseError> errors)
    {
        _file = file;
        _errors = errors;
        _lexer = new Lexer(text, (l, m) => errors.Add(new ParseError(l, m)));
        _tok = Advance();
    }

    public static List<Node> Parse(SourceFile file, string text, List<ParseError> errors)
    {
        var p = new Parser(file, text, errors);
        var root = new List<Node>();
        p.ParseStatements(root, null, topLevel: true, openLine: 0);
        return root;
    }

    private Token Advance()
    {
        if (_peeked is { } pk) { _peeked = null; _tok = pk; return pk; }
        _tok = _lexer.Next();
        return _tok;
    }

    private Token PeekNext()
    {
        _peeked ??= _lexer.Next();
        return _peeked.Value;
    }

    private void ParseStatements(List<Node> into, Node? parent, bool topLevel, int openLine)
    {
        while (true)
        {
            var t = _tok;
            switch (t.Kind)
            {
                case TokenKind.Eof:
                    if (!topLevel)
                        _errors.Add(new ParseError(openLine,
                            $"Block opened here (under '{parent?.Key ?? "{"}') is never closed: missing '}}' before end of file"));
                    return;

                case TokenKind.Close:
                    if (topLevel)
                    {
                        _errors.Add(new ParseError(t.Line, "Unexpected '}' at top level: extra closing brace"));
                        Advance();
                        continue;
                    }
                    Advance();
                    return;

                case TokenKind.Open:
                {
                    // bare block (e.g. list of blocks)
                    Advance();
                    var node = new Node { File = _file, Line = t.Line, Children = new List<Node>(), Parent = parent };
                    ParseStatements(node.Children, node, false, t.Line);
                    into.Add(node);
                    continue;
                }

                case TokenKind.Operator:
                    _errors.Add(new ParseError(t.Line, $"Unexpected operator '{t.Text}' with no key before it"));
                    Advance();
                    continue;

                case TokenKind.Word:
                case TokenKind.String:
                {
                    var next = PeekNext();
                    if (next.Kind == TokenKind.Operator)
                    {
                        Advance(); // now at operator
                        var op = _tok.Text;
                        Advance(); // now at value
                        var v = _tok;
                        if (v.Kind == TokenKind.Open)
                        {
                            Advance();
                            var node = new Node
                            {
                                Key = t.Text, Op = op, File = _file, Line = t.Line,
                                Children = new List<Node>(), Parent = parent
                            };
                            ParseStatements(node.Children, node, false, v.Line);
                            into.Add(node);
                        }
                        else if (v.Kind is TokenKind.Word or TokenKind.String)
                        {
                            Advance();
                            into.Add(new Node
                            {
                                Key = t.Text, Op = op, Value = v.Text, ValueQuoted = v.Kind == TokenKind.String,
                                File = _file, Line = t.Line, Parent = parent
                            });
                        }
                        else
                        {
                            _errors.Add(new ParseError(t.Line, $"Missing value after '{t.Text} {op}'"));
                            into.Add(new Node { Key = t.Text, Op = op, Value = "", File = _file, Line = t.Line, Parent = parent });
                            // do not consume: let the loop handle '}' / EOF
                        }
                    }
                    else
                    {
                        Advance();
                        into.Add(new Node
                        {
                            Value = t.Text, ValueQuoted = t.Kind == TokenKind.String,
                            File = _file, Line = t.Line, Parent = parent
                        });
                    }
                    continue;
                }
            }
        }
    }
}
