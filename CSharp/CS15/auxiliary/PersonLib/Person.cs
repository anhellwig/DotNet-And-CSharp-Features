namespace PersonLib;

public closed record Person;
public sealed record Manager : Person;
public record Developer : Person;

// You can only derive from a closed type in the same assembly.
// You cannot further derive a subtype in a *different* assembly.
