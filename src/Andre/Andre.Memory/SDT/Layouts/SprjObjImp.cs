using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjObjImp</summary>
[GameClass("NS_SPRJ::SprjObjImp", Vtable = 0x2B372D8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct SprjObjImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of E9FBF0; points to an object: reads its +0 (UInt64); passed as r9 to EA0220.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
