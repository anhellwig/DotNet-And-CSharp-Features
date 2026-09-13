CustomCollection collection = new([1, 2, 3, 4, 5]);

Console.WriteLine(collection[3]);



class CustomCollection
{
    private readonly int[] values;

    public CustomCollection(ReadOnlySpan<int> values)
    {
        this.values = values.ToArray();
    }

    public int Count => values.Length;
    public int ElementAt(int index) => values[index];
}

static class CustomCollectionIndexer
{
    extension(CustomCollection collection)
    {
        public int this[int index] => collection.ElementAt(index);
    }
}
