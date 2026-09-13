int[] numbers = [.. Enumerable.Range(1, 13).Select(x => x * x)];
Random.Shared.Shuffle(numbers);

Comparer<int> stringComparer = Comparer<int>.Create((x, y) => x.ToString().CompareTo(y.ToString()));
SortedSet<int> set = [with(comparer: stringComparer), ..numbers];

CustomCollection collection = [with('!'), .. numbers]; // Create overload with delimiter gets called

Console.WriteLine(string.Join(", ", numbers));
Console.WriteLine(string.Join(", ", set));
Console.WriteLine(string.Join(", ", collection));



[System.Runtime.CompilerServices.CollectionBuilder(typeof(CustomCollection), nameof(Create))]
class CustomCollection
{
    private readonly char delimiter = ',';
    private readonly int[] values;

    private CustomCollection(ReadOnlySpan<int> values)
    {
        this.values = values.ToArray();
    }

    private CustomCollection(char delimiter, ReadOnlySpan<int> values)
    {
        this.delimiter = delimiter;
        this.values = values.ToArray();
    }

    public static CustomCollection Create(ReadOnlySpan<int> values) => new(values);
    public static CustomCollection Create(char delimiter, ReadOnlySpan<int> values) => new(delimiter, values);

    public IEnumerator<int> GetEnumerator() => values.AsEnumerable().GetEnumerator();
    public override string ToString() => string.Join($"{delimiter} ", values);
}
