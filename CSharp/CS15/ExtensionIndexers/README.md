# Extension indexers

In C# 15, you can declare not only extension properties and extension methods, but also indexers in an `extension` block.

## Example

```csharp
static class CustomCollectionIndexer
{
    extension(CustomCollection collection)
    {
        public int this[int index] => collection.ElementAt(index);
    }
}
```

## Further information

* [Language reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/extension-indexers)
* [Feature specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/extension#extension-indexers)
