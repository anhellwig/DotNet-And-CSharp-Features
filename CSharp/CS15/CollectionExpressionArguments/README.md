# Collection expression arguments

In C# 15, you can pass arguments to a constructor of a collection type using `with()` as first argument in a collection expression.
It can also be applied to factory methods declared by the `CollectionBuilderAttribute`.

## Example

```csharp
int[] numbers = [.. Enumerable.Range(1, 13).Select(x => x * x)];
Random.Shared.Shuffle(numbers);

Comparer<int> stringComparer = Comparer<int>.Create((x, y) => x.ToString().CompareTo(y.ToString()));
SortedSet<int> set = [with(comparer: stringComparer), ..numbers];

Console.WriteLine(string.Join(", ", numbers));
Console.WriteLine(string.Join(", ", set));
```

Example output:
```
16, 144, 9, 81, 1, 49, 169, 121, 64, 100, 4, 36, 25
1, 100, 121, 144, 16, 169, 25, 36, 4, 49, 64, 81, 9
```

## Further information

* [Language reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions#collection-expression-arguments)
* [Feature specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/collection-expression-arguments)
