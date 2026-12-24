using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSessionManagerImp points to at 0x30. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSSessionManagerImp+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2070)]
public unsafe struct CSSessionManager_30
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>vtable of an embedded CS::CSFixedList&lt;CS::DP_MAPOWNER_NOTIFY_WORLDBLOCK,256&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x48)]
    public nint FixedList_DP_MAPOWNER_NOTIFY_WORLDBLOCK_256;

    [FieldOffset(0x68)]
    public byte Unk_68;

    [FieldOffset(0x88)]
    public byte Unk_88;

    [FieldOffset(0xA8)]
    public byte Unk_A8;

    [FieldOffset(0xC8)]
    public byte Unk_C8;

    [FieldOffset(0x2058)]
    public ulong Unk_2058;

    [FieldOffset(0x2068)]
    public ulong Unk_2068;
}
