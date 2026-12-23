namespace AocHelper;

public static class Diagnostics
{
    public static void Assert(bool condition, string? message = null)
    {
        if (!condition) {
            throw new AssertionException(message);
        }
    }
}

internal class AssertionException : Exception
{
    public AssertionException(string? message = null) : base("Assertion failed. " + message) { }
}