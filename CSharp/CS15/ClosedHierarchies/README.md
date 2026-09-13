# Closed hierarchies

C# 15 introduces the `closed` modifier for classes, which allows you to define a closed hierarchy of types.
When a class is marked as `closed`, it cannot be inherited outside of its assembly, and all derived types must be defined in the same assembly.
A `switch` expression does not need a default arm if ît handles all direct descendants.

## Example

```csharp
static string Describe(Person p) => p switch
{
    Manager => "mgr",
    Developer => "dev"
    // no default arm needed
};

Console.WriteLine(Describe(new Developer()));

closed record Person;
sealed record Manager : Person;
sealed record Developer : Person;
```

## Further information

* [Closed hierarchy patterns](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns#closed-hierarchy-patterns)
* [`closed` keyword](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/closed)
* [Feature specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/closed-hierarchies)
* [Closed class hierarchies (Andrew Lock)](https://andrewlock.net/exploring-the-dotnet-11-preview-4-closed-class-hierarchies/)
