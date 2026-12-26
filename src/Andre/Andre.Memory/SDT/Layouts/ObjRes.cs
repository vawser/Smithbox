using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ObjRes</summary>
[GameClass("NS_SPRJ::ObjRes", Vtable = 0x29EA070, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct ObjRes
{
    [FieldOffset(0x0)]
    public SprjStepLocal_ObjRes Base;

    [FieldOffset(0xA8)]
    public SprjEzUpdateTask_SprjEzRabbitTask_ObjRes EzUpdateTask_SprjEzRabbitTask_ObjRes;

    /// <summary>Not named yet. Seen: bits 8 tested; and FFFFFFFFFFFFFFF0h; and -9.</summary>
    [FieldOffset(0xE8)]
    public uint Unk_E8;

    /// <summary>Not named yet. Seen: passed as rcx to 86E3A0; set to argument r8.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;
}
