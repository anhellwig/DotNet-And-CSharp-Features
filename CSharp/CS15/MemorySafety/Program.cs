// Example 1:

int ptrSize = sizeof(byte*);
Console.WriteLine($"Size of pointer: {ptrSize} bytes");

// Example 2:

int number = 42;
// Declaring a pointer does not need the unsafe keyword any more.
int* pointer = &number;

unsafe
{
    // Dereferencing pointers still needs unsafe context.
    Console.WriteLine($"The number is: {*pointer}");
}

// Example 3:

int[] numbers = [10, 20, 30];
fixed (int* first = numbers)
{
    // unsafe context for a single expression:
    Console.WriteLine($"Obtained value: {unsafe (SquarePtrParam(first))}");
}

// Example 4:

byte* unmanaged = stackalloc byte[100];

unsafe
{
    for (int i = 0; i < 100; i++)
    {
        unmanaged[i] = (byte)i;
    }
}

Console.WriteLine($"Obtained int value from byte pointer: {ReadInt32(unmanaged)}");



static int SquarePtrParam(int* p)
{
    unsafe { return (*p) * (*p); }
}

static int ReadInt32(byte* source)
{
    unsafe
    {
        return *(int*)source;
    }
}
