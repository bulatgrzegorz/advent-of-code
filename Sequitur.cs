namespace adventOfCode;


using System;
using System.Collections.Generic;
using System.Linq;

public sealed class Sequitur
{
    private const int FirstRuleId = char.MaxValue + 1;

    private sealed class Rule(long length)
    {
        public readonly LinkedList<int> Body = new();

        public readonly HashSet<LinkedListNode<int>> References = new();

        public long Length { get; } = length;
    }

    private readonly LinkedList<int> _root = new();

    private readonly Dictionary<int, Rule> _rules = new();

    private readonly Dictionary<LinkedList<int>, int> _owners = new();

    private readonly Dictionary<(int Left, int Right), HashSet<LinkedListNode<int>>> _digrams = new();

    private readonly Queue<(int Left, int Right)> _dirtyDigrams = new();

    private readonly Queue<int> _dirtyRules = new();

    private int _nextRuleId = FirstRuleId;

    public long Length { get; private set; }

    public int RuleCount => _rules.Count;

    public long StoredSymbolCount => _root.Count + _rules.Values.Sum(r => (long)r.Body.Count);

    public double CompressionRatio => Length == 0 ? 1 : (double)Length / StoredSymbolCount;

    public char this[long index] => ReadAt(index);

    public Sequitur(string initial = "")
    {
        Append(initial.AsSpan());
    }
    
    public void Append(string input)
    {
        Append(input.AsSpan());
    }

    public void Append(ReadOnlySpan<char> input)
    {
        Span<int> symbol = stackalloc int[1];

        foreach (var character in input)
        {
            var newLength = checked(Length + 1);

            symbol[0] = character;

            Replace(_root, null, 0, symbol);

            Length = newLength;

            Normalize();
        }
    }

    public char ReadAt(long index)
    {
        if (index < 0 || index >= Length)
            throw new ArgumentOutOfRangeException(nameof(index));

        var body = _root;

        while (true)
        {
            foreach (var symbol in body)
            {
                var length = SymbolLength(symbol);

                if (index >= length)
                {
                    index -= length;
                    continue;
                }

                if (symbol < FirstRuleId)
                    return (char)symbol;

                body = _rules[symbol].Body;
                break;
            }
        }
    }

    public string Read(long offset, int length)
    {
        if (offset < 0 || offset > Length)
            throw new ArgumentOutOfRangeException(nameof(offset));

        if (length < 0 || length > Length - offset)
            throw new ArgumentOutOfRangeException(nameof(length));

        return string.Create(
            length,
            (Sequence: this, Offset: offset),
            static (span, state) =>
            {
                state.Sequence.Read(state.Offset, span);
            });
    }

    public int Read(long offset, Span<char> destination)
    {
        if (offset < 0 || offset > Length)
            throw new ArgumentOutOfRangeException(nameof(offset));

        if (destination.IsEmpty || offset == Length)
            return 0;

        var stack = new Stack<LinkedListNode<int>>();

        var node = _root.First;
        var written = 0;

        while (written < destination.Length)
        {
            if (node is null)
            {
                if (!stack.TryPop(out node))
                    break;

                continue;
            }

            var symbol = node.Value;
            var length = SymbolLength(symbol);

            // Skip the entire rule without expanding it.
            if (offset >= length)
            {
                offset -= length;
                node = node.Next;
                continue;
            }

            // Terminal symbol.
            if (symbol < FirstRuleId)
            {
                destination[written++] = (char)symbol;

                node = node.Next;
                offset = 0;

                continue;
            }

            // Remember where to resume after expanding the rule.
            if (node.Next is { } next)
                stack.Push(next);

            node = _rules[symbol].Body.First;
        }

        return written;
    }

    // --------------------------------------------------
    // Symbol helpers
    // --------------------------------------------------

    private long SymbolLength(int symbol)
    {
        return symbol < FirstRuleId
            ? 1
            : _rules[symbol].Length;
    }

    private static bool Overlap(
        LinkedListNode<int> a,
        LinkedListNode<int> b)
    {
        return a == b || a.Next == b || b.Next == a;
    }

    // --------------------------------------------------
    // Digram index
    // --------------------------------------------------

    private void AddDigram(LinkedListNode<int>? node)
    {
        if (node?.Next is not { } next)
            return;

        var key = (node.Value, next.Value);

        if (!_digrams.TryGetValue(key, out var locations))
        {
            locations = new();
            _digrams.Add(key, locations);
        }

        locations.Add(node);

        if (locations.Count > 1)
            _dirtyDigrams.Enqueue(key);
    }

    private void RemoveDigram(LinkedListNode<int>? node)
    {
        if (node?.Next is not { } next)
            return;

        var key = (node.Value, next.Value);

        var locations = _digrams[key];

        locations.Remove(node);

        if (locations.Count == 0)
            _digrams.Remove(key);
    }

    private bool HasDuplicate((int Left, int Right) key)
    {
        if (!_digrams.TryGetValue(key, out var locations))
            return false;

        if (locations.Count > 2)
            return true;

        if (locations.Count < 2)
            return false;

        return !Overlap(
            locations.First(),
            locations.Last());
    }

    // --------------------------------------------------
    // Rule reference tracking
    // --------------------------------------------------

    private void AddReference(LinkedListNode<int> node)
    {
        if (node.Value < FirstRuleId)
            return;

        _rules[node.Value].References.Add(node);
    }

    private void RemoveReference(LinkedListNode<int> node)
    {
        if (node.Value < FirstRuleId)
            return;

        var rule = _rules[node.Value];

        rule.References.Remove(node);

        if (rule.References.Count < 2)
            _dirtyRules.Enqueue(node.Value);
    }

    // --------------------------------------------------
    // Grammar mutation
    // --------------------------------------------------

    private void Replace(
        LinkedList<int> body,
        LinkedListNode<int>? first,
        int count,
        ReadOnlySpan<int> replacement)
    {
        var previous = first is null
            ? body.Last
            : first.Previous;

        // Remove affected digrams before modifying links.
        RemoveDigram(previous);

        var next = first;

        for (int i = 0; i < count; i++)
        {
            RemoveDigram(next);
            next = next!.Next;
        }

        // Remove old symbols.
        var current = first;

        for (int i = 0; i < count; i++)
        {
            var removed = current!;
            current = removed.Next;

            RemoveReference(removed);
            body.Remove(removed);
        }

        // Insert replacement symbols.
        foreach (var symbol in replacement)
        {
            var node = next is null
                ? body.AddLast(symbol)
                : body.AddBefore(next, symbol);

            AddReference(node);
            AddDigram(previous);

            previous = node;
        }

        AddDigram(previous);
    }

    private int CreateRule(int left, int right)
    {
        var id = checked(_nextRuleId++);

        var length = checked(
            SymbolLength(left) + SymbolLength(right));

        var rule = new Rule(length);

        _rules.Add(id, rule);
        _owners.Add(rule.Body, id);

        Replace(
            rule.Body,
            null,
            0,
            [left, right]);

        return id;
    }

    private void ReplacePair(
        LinkedListNode<int> node,
        int ruleId)
    {
        Replace(
            node.List!,
            node,
            2,
            [ruleId]);
    }

    // --------------------------------------------------
    // SEQUITUR invariant 1: digram uniqueness
    // --------------------------------------------------

    private void ResolveDigram((int Left, int Right) key)
    {
        if (!_digrams.TryGetValue(key, out var locations)
            || locations.Count < 2)
            return;

        // Reuse an existing rule if its entire body
        // consists of this digram.
        foreach (var node in locations)
        {
            var body = node.List!;

            if (body.Count == 2 &&
                _owners.TryGetValue(body, out var ruleId))
            {
                var other = locations.First(x => x != node);

                ReplacePair(other, ruleId);

                return;
            }
        }

        // Among three distinct occurrences, at least
        // two must be non-overlapping.
        var candidates = locations.Take(3).ToArray();

        for (int i = 0; i < candidates.Length; i++)
        {
            for (int j = i + 1; j < candidates.Length; j++)
            {
                var a = candidates[i];
                var b = candidates[j];

                if (Overlap(a, b))
                    continue;

                var id = CreateRule(key.Left, key.Right);

                ReplacePair(a, id);
                ReplacePair(b, id);

                return;
            }
        }
    }

    // --------------------------------------------------
    // SEQUITUR invariant 2: rule utility
    // --------------------------------------------------

    private void ResolveRule(int id)
    {
        if (!_rules.TryGetValue(id, out var rule))
            return;

        if (rule.References.Count >= 2)
            return;

        // Inline the rule if exactly one reference remains.
        if (rule.References.Count == 1)
        {
            var reference = rule.References.First();

            Replace(
                reference.List!,
                reference,
                1,
                rule.Body.ToArray());
        }

        // Remove the obsolete rule.
        Replace(
            rule.Body,
            rule.Body.First,
            rule.Body.Count,
            ReadOnlySpan<int>.Empty);

        _owners.Remove(rule.Body);
        _rules.Remove(id);
    }

    // --------------------------------------------------
    // Restore grammar invariants
    // --------------------------------------------------

    private void Normalize()
    {
        while (true)
        {
            if (_dirtyRules.TryDequeue(out var ruleId))
            {
                ResolveRule(ruleId);
                continue;
            }

            if (_dirtyDigrams.TryDequeue(out var digram))
            {
                ResolveDigram(digram);

                if (HasDuplicate(digram))
                    _dirtyDigrams.Enqueue(digram);

                continue;
            }

            break;
        }
    }

    // --------------------------------------------------
    // Diagnostics
    // --------------------------------------------------

    // private static string FormatSymbol(int symbol)
    // {
    //     return symbol < FirstRuleId
    //         ? ((char)symbol).ToString()
    //         : $"R{symbol - FirstRuleId}";
    // }
    //
    // public string DumpGrammar()
    // {
    //     var result = new System.Text.StringBuilder();
    //
    //     result.Append("S -> ");
    //     result.AppendLine(
    //         string.Join(" ", _root.Select(FormatSymbol)));
    //
    //     foreach (var (id, rule) in _rules.OrderBy(x => x.Key))
    //     {
    //         result.Append($"R{id - FirstRuleId} -> ");
    //
    //         result.Append(
    //             string.Join(" ", rule.Body.Select(FormatSymbol)));
    //
    //         result.AppendLine(
    //             $" [Length: {rule.Length}, Refs: {rule.References.Count}]");
    //     }
    //
    //     return result.ToString();
    // }
}
