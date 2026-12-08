# Labeled `break` and `continue`

A `break` or `continue` statement can now optionally specify a label that identifies an enclosing iteration statement to continue.

## Example

```csharp
string[][] strings =
[
    ["Lorem", "ipsum", "dolor", "sit", "amet."],
    ["Consetetur", "sadipscing", "elitr."],
    ["No", "sea", "takimata", "sanctus", "est."]
];

outerLoop:
for (int i = 0; i < strings.Length; i++)
{
    for (int j = 0; j < strings[i].Length; j++)
    {
        if (strings[i][j].StartsWith("sa"))
        {
            continue outerLoop; // continues with the next iteration of the outer loop, i++ is next statement
        }

        if (strings[i][j].StartsWith('e'))
        {
            break outerLoop; // exits the outer loop
        }

        Console.Write($"{strings[i][j]} ");
    }

    Console.WriteLine();
}
```

## Further information

* [Language reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/jump-statements)
* [Feature specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/labeled-break-continue)
* [Labeled Loops in C# 15 (Tim Corey)](https://www.youtube.com/watch?v=bVBSpr-FZxs)
