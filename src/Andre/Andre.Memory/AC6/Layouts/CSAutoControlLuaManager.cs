using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSAutoControlLuaManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSAutoControlLuaManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSAutoControlLuaManager
{
    /// <summary>Not named yet. Seen: passed as rdx to 16690E0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
