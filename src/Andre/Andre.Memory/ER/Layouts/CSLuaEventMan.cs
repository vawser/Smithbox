using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSLuaEventManImp. Its size isn't known: the struct ends at the last field found. Runs the Lua event scripts.</summary>
[GameClass("CS::CSLuaEventManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSLuaEventMan
{
    [FieldOffset(0x0)]
    [Source("58DA10 makes it")]
    public CSLuaEventObserver* Observer;

    [FieldOffset(0x8)]
    [Source("constructor makes it")]
    public CSLuaEventProxy* EventProxy;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 40; address passed as rdx to 1B85C0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
