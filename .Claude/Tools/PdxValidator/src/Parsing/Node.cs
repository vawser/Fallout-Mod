namespace PdxValidator.Parsing;

/// <summary>
/// One statement in a Clausewitz script file.
/// Forms:
///   key = value          (Key set, Op set, Value set)
///   key = { ... }        (Key set, Op set, Children set)
///   value                (bare list item: Key null, Value set)
///   { ... }              (bare block: Key null, Children set)
/// </summary>
public sealed class Node
{
    public string? Key { get; init; }
    public string? Op { get; init; }
    public string? Value { get; init; }
    public bool ValueQuoted { get; init; }
    public List<Node>? Children { get; set; }
    public Node? Parent { get; set; }
    public required SourceFile File { get; init; }
    public int Line { get; init; }

    public bool IsBlock => Children != null;
    public bool IsLeaf => Children == null;

    public IEnumerable<Node> Kids => Children ?? Enumerable.Empty<Node>();

    /// <summary>First child with given key (case-insensitive).</summary>
    public Node? Child(string key) =>
        Children?.FirstOrDefault(c => c.Key != null && c.Key.Equals(key, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Node> ChildrenNamed(string key) =>
        Kids.Where(c => c.Key != null && c.Key.Equals(key, StringComparison.OrdinalIgnoreCase));

    /// <summary>Value of a leaf child, or null.</summary>
    public string? ChildValue(string key) => Child(key)?.Value;

    public IEnumerable<Node> Descendants()
    {
        if (Children == null) yield break;
        foreach (var c in Children)
        {
            yield return c;
            foreach (var d in c.Descendants()) yield return d;
        }
    }

    public IEnumerable<Node> Ancestors()
    {
        for (var p = Parent; p != null; p = p.Parent) yield return p;
    }

    public int Depth => Ancestors().Count();

    public string Location => $"{File.RelativePath}:{Line}";

    public bool IsYes(string key) => string.Equals(ChildValue(key), "yes", StringComparison.OrdinalIgnoreCase);

    public override string ToString() =>
        Key == null ? (IsBlock ? "{...}" : Value ?? "") : (IsBlock ? $"{Key} {Op} {{...}}" : $"{Key} {Op} {Value}");
}
