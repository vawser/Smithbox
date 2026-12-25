using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSLodImp points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSLodImp+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSLodImp_28
{
    /// <summary>First level of detail item in use.</summary>
    [FieldOffset(0x0)]
    [Source("B52C60 and B536F0 start here and follow the pointer at 80 of each item")]
    public nint First;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 8 of CS::CSLodImp+28; passed as rdx to virtual 10 of CS::CSLodImp+28; address passed as rcx to virtual 10 of CS::CSLodImp+28.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
