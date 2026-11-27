using Sprint3.Services;

internal static class IntegrationAssert
{
    public static void True(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    public static void Equal<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"{message} Expected '{expected}', received '{actual}'.");
    }

    public static async Task DomainErrorAsync(Func<Task> operation, int expectedStatusCode, string message)
    {
        try
        {
            await operation();
        }
        catch (DomainException exception)
        {
            Equal(expectedStatusCode, exception.StatusCode, message);
            return;
        }

        throw new InvalidOperationException($"{message} Expected DomainException {expectedStatusCode}.");
    }
}
