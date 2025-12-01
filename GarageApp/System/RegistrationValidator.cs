public static class RegistrationValidator
{
    private static readonly HashSet<string> UsedRegistrations = new HashSet<string>();
    private static readonly object lockObject = new object();

    public static void EnsureUnique(string registration)
    {
        if (string.IsNullOrWhiteSpace(registration))
            throw new ArgumentException("Registration cannot be empty.", nameof(registration));

        string reg = registration.Trim().ToUpperInvariant();

        lock (lockObject)
        {
            if (UsedRegistrations.Contains(reg))
                throw new ArgumentException($"Registration '{registration}' is already used.");

            UsedRegistrations.Add(reg);
        }
    }

    public static void Release(string registration)
    {
        if (string.IsNullOrWhiteSpace(registration))
            return;

        string reg = registration.Trim().ToUpperInvariant();

        lock (lockObject)
        {
            UsedRegistrations.Remove(reg);
        }
    }

    public static bool IsUsed(string registration)
    {
        if (string.IsNullOrWhiteSpace(registration))
            return false;

        string reg = registration.Trim().ToUpperInvariant();

        lock (lockObject)
        {
            return UsedRegistrations.Contains(reg);
        }
    }

    // To reset
    public static void Clear()
    {
        lock (lockObject)
        {
            UsedRegistrations.Clear();
        }
    }

    public static int Count
    {
        get
        {
            lock (lockObject)
            {
                return UsedRegistrations.Count;
            }
        }
    }
}
