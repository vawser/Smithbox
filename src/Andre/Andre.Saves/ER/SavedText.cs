using System.Runtime.InteropServices;

namespace Andre.Saves.ER;

/// <summary>UTF-16 text in a field of fixed length, ended by a zero.</summary>
static class SavedText
{
    public static string Get(ReadOnlySpan<ushort> field)
    {
        int end = field.IndexOf((ushort)0);
        return new string(MemoryMarshal.Cast<ushort, char>(end < 0 ? field : field[..end]));
    }

    public static void Set(Span<ushort> field, string value)
    {
        if (value.Length >= field.Length)
            throw new ArgumentException($"The text can have at most {field.Length - 1} characters.", nameof(value));

        field.Clear();
        for (int i = 0; i < value.Length; i++)
            field[i] = value[i];
    }
}
