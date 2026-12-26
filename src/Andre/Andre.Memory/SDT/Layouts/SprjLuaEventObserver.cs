using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjLuaEventObserver</summary>
[GameClass("NS_SPRJ::SprjLuaEventObserver", Vtable = 0x2974300, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjLuaEventObserver
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 67D8C0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 680110; points to a table of 1-byte steps (UInt16); is an index into a table.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to a calculation with the result of 23313CC; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
