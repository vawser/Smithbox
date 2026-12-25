using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScaleformSwfPlayer</summary>
[GameClass("CS::CSScaleformSwfPlayer", Vtable = 0x2BC0730, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSScaleformSwfPlayer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of D74390; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 158.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as rcx to 4C196A; address passed as rcx to 115ACF0; tested for 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 40; tested for 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x78)]
    public byte Unk_78;
}
