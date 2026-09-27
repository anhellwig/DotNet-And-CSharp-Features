string[][] strings =
[
    ["Lorem", "ipsum", "dolor", "sit", "amet.", "EOL"],
    ["Consetetur", "sadipscing", "elitr.", "EOL"],
    ["No", "sea", "takimata", "sanctus", "est.", "EOL"]
];

outerLoop:
for (int i = 0; i < strings.Length; i++)
{
    for (int j = 0; j < strings[i].Length; j++)
    {
        if (strings[i][j] == "EOL")
        {
            break; // exits the inner loop, next statement will be line break
        }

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
