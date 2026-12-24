using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::DmgHitRecordManImp points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::DmgHitRecordManImp+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct DmgHitRecordMan_18
{
    [FieldOffset(0x10)]
    public DmgHitRecordMan_18* Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;
}
