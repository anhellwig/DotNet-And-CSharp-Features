# Memory safety

C# 15 contains a new memory safety model as a preview feature. You need to add the `preview` language version and enable the `updated-memory-safety-rules` feature. The updated model will probably be part of C# 16 and .NET 12.

Some operations don't require a unsafe context anymore, if they don't dereference pointers. Also, C# 15 adds an `unsafe()` expression which can be used e.g. in a field initializer.

## Example

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <LangVersion>preview</LangVersion>
    <Features>$(Features);updated-memory-safety-rules</Features>
  </PropertyGroup>
</Project>
```

```csharp
// allowed without unsafe context:
byte* unmanaged = stackalloc byte[100];

int value = unsafe (DoCalculation(pointer));
```

## Further information

* [Language reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/unsafe-code#the-updated-memory-safety-model-preview)
* [Feature specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/unsafe-evolution)
* [Compiler options](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-options/language#enable-the-updated-memory-safety-rules)
