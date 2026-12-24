using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjPersCam</summary>
[GameClass("NS_SPRJ::SprjPersCam", Vtable = 0x29DF2A8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SprjPersCam
{
    [FieldOffset(0x0)]
    public SprjCam Base;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    public uint Unk_5C;
}
