using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CsAiTurnMoveBehavior</summary>
[GameClass("NS_SPRJ::CsAiTurnMoveBehavior", Vtable = 0x29475D8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CsAiTurnMoveBehavior
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +9050 (UInt32); points to an object: reads its +20 (UInt64); points to an object: reads its +73D0 (Packed128_Float32).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with 0; passed as r8 to 4794B0; sub 1.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Not named yet. Seen: address passed as r8 to 5A7BE0.</summary>
    [FieldOffset(0x14)]
    public float Unk_14;

    /// <summary>Not named yet. Seen: set to 41700000h.</summary>
    [FieldOffset(0x18)]
    public float Unk_18;

    [FieldOffset(0x1C)]
    public float Unk_1C;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public byte Unk_20;
}
