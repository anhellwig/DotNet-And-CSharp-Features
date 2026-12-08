# Union types

C# 15 introduces union types, i.e. value that can be one of several case types. See the language reference for more information on type conversion, pattern matching, nullability, and other details.

## Example

```csharp
record Ok(string Message);
record Error(string Message);
readonly union Result(Ok, Error);

Result result = await CallApi();
switch (result)
{
    case Ok ok:
        // ...
        break;
    case Error error:
        // ...
        break;
}
```

## Further information

* [Language reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/union)
* [Feature specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/unions)
* [Unions in C# 15 and When to Use Them (Tim Corey)](https://www.youtube.com/watch?v=ygXPTEKMpYg)
