using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CsAiAvoidChrMoveBehavior</summary>
[GameClass("NS_SPRJ::CsAiAvoidChrMoveBehavior", Vtable = 0x29473B0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CsAiAvoidChrMoveBehavior
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +73D0 (Packed128_Float32); passed as rcx to 604280; set through 5A6DD0 to argument rdx, by 5A65E0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as rcx to 5ABBC0; passed as rcx to 5ABC60.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; address passed as r8 to 25E1A80; set to 0.</summary>
    [FieldOffset(0x18)]
    public byte Unk_18;
}
