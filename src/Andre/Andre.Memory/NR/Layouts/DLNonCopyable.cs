using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLUT::DLNonCopyable</summary>
[GameClass("DLUT::DLNonCopyable", Vtable = 0x2BDA390, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct DLNonCopyable
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public DLHybridStr_1_7_DLCodedStr_1 DLHybridStr_1_7_DLCodedStr_1;
    [FieldOffset(0x40)] public byte Unk_40;
    [FieldOffset(0x48)] public byte Unk_48;
    [FieldOffset(0x4C)] public uint Unk_4C;
    [FieldOffset(0x50)] public byte Unk_50;
    [FieldOffset(0x54)] public uint Unk_54;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public byte Unk_60;
    [FieldOffset(0x64)] public uint Unk_64;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public byte Unk_78;
    [FieldOffset(0x7C)] public uint Unk_7C;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public byte Unk_90;
    [FieldOffset(0x94)] public uint Unk_94;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public byte Unk_A8;
    [FieldOffset(0xAC)] public uint Unk_AC;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xC4)] public uint Unk_C4;
    [FieldOffset(0xC8)] public ulong Unk_C8;

    /// <summary>vtable of an embedded DLTX::DLInplaceStr&lt;1,64,DLTX::DLCodedStr&lt;1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xD0)] public nint DLInplaceStr_1_64_DLCodedStr_1;
    [FieldOffset(0xF0)] public ulong Unk_F0;

    /// <summary>vtable of an embedded DLTX::DLInplaceStr&lt;1,64,DLTX::DLCodedStr&lt;1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xF8)] public nint DLInplaceStr_1_64_DLCodedStr_1_F8;
    [FieldOffset(0x100)] public byte Unk_100;
    [FieldOffset(0x114)] public uint Unk_114;
    [FieldOffset(0x118)] public ulong Unk_118;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x130)] public byte Unk_130;
}
