using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjScaleformSwfPlayer</summary>
[GameClass("NS_SPRJ::SprjScaleformSwfPlayer", Vtable = 0x2BA1E38, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct SprjScaleformSwfPlayer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of 10F14C0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual C0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as r9 to 157A90.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: passed as rcx to 2098F70; address passed as rcx to 20B5810; tested for 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 40; tested for 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x88)]
    public DLPlainSpinLock DLPlainSpinLock;

    /// <summary>Not named yet. Seen: used in sub with NS_SPRJ::SprjScaleformSwfPlayer+B0; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: sub NS_SPRJ::SprjScaleformSwfPlayer+A8; set to 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: set to the result of 10EEB00; compared with 0; passed as rdx to 25DD590.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;
}
