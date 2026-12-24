using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSLuaConsoleServer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSLuaConsoleServer")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSLuaConsoleServer
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
