// You can assign any case type value.
Result result = new Ok("Operation completed successfully.");
Result result2 = new Error("An error occurred.");

Console.WriteLine(result.GetMessage());

// Content is stored as `object?` reference:
Console.WriteLine(result.Value);
Console.WriteLine(result2.Value);



record Ok(string Message);
record Error(string Message);

readonly union Result(Ok, Error)
{
    // You can declare additional members in the union type, such as methods or properties.
    public readonly string GetMessage() => this switch
    {
        Ok ok => $"Success: {ok.Message}",
        Error error => $"Error: {error.Message}"
        // no default arm needed because all cases are covered
    };
}
