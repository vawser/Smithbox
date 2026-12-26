using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SosSignMan</summary>
[GameClass("NS_SPRJ::SosSignMan", Vtable = 0x2A19ED0, Size = 0x320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x320)]
public unsafe struct SosSignMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 9B35A0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of 9AF730; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 9B09D0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: set to the result of 9AF6E0; points to a table of 1-byte steps (UInt32); compared with .</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 3FE760.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: set to the result of 3FE760; points to a table of 1-byte steps (UInt16); is an index into a table.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 9AF780.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: set to the result of 9AF780; points to a table of 1-byte steps (UInt16); is an index into a table.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SosSignMan+88; set to the result of 9B36C0; passed as rcx to 9AAE70.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: set to the result of 9AF7E0; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: passed as rdx to A4BF90; tested for 0; set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xE0)]
    public ChrAsm ChrAsm;

    /// <summary>vtable of an embedded NS_SPRJ::ChrBodyScale, whose own fields aren't traced</summary>
    [FieldOffset(0x188)]
    public nint ChrBodyScale;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 3D4A00.</summary>
    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    /// <summary>Not named yet. Seen: used in sub with NS_SPRJ::SosSignMan+2D0; tested for 0; set to 0.</summary>
    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    /// <summary>Not named yet. Seen: sub NS_SPRJ::SosSignMan+2C0; set to 0.</summary>
    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;
}
