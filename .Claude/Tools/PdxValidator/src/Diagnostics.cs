namespace PdxValidator;

public enum Severity { Info = 0, Warning = 1, Error = 2 }

public sealed record Diagnostic(string Check, Severity Severity, string File, int Line, string Message)
{
    public string Location => Line > 0 ? $"{File}:{Line}" : File;
}

public sealed class DiagnosticSink
{
    private readonly List<Diagnostic> _items = new();
    public IReadOnlyList<Diagnostic> Items => _items;

    public void Add(string check, Severity sev, string file, int line, string message) =>
        _items.Add(new Diagnostic(check, sev, file, line, message));

    public void Add(string check, Severity sev, Parsing.Node at, string message) =>
        Add(check, sev, at.File.RelativePath, at.Line, message);

    public void Add(string check, Severity sev, SourceFile f, int line, string message) =>
        Add(check, sev, f.RelativePath, line, message);
}
