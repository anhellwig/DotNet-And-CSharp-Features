using PersonLib;

static string Describe(Person p) => p switch
{
    Manager => "mgr",
    JuniorDeveloper => "jun",
    Developer => "dev", // Reachable, beause the more specific subtype is handled first.
    // Without `closed` keyword, you would get a CS8509 warning here, because the compiler cannot know if all cases are covered.
}; 

static string DescribeGeneric<T>(T p) where T : Person => p switch // type parameter constrained to a closed class
{
    Manager => "mgr",
    JuniorDeveloper => "jun",
    Developer => "dev"
};

Console.WriteLine(Describe(new Developer()));
Console.WriteLine(DescribeGeneric(new JuniorDeveloper()));

//Console.WriteLine(Describe(new Person())); // error: Closed classes are implicitly abstract.

//record class JuniorDeveloper : Person; // error: You cannot use a closed type as base type in a different assembly...
record class JuniorDeveloper : Developer; // ... but a descendant of a closed class is non-closed, so you can derive a subtype.
