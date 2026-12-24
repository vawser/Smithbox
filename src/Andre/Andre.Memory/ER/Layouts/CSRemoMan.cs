using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRemoMan. Loads and plays cutscenes one after another.</summary>
[GameClass("CS::CSRemoMan", Vtable = 0x2B57FC8, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct CSRemoMan
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSRemoMan Base;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Head of the list of cutscenes that are being played.</summary>
    [FieldOffset(0xB0)]
    [Source("update takes the first entry as the cutscene that plays")]
    public nint ActiveRemosHead;

    [FieldOffset(0xB8)]
    [Source("list size beside its head")]
    public long ActiveRemoCount;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Head of the list of cutscenes that wait to start.</summary>
    [FieldOffset(0xC8)]
    [Source("AABAB0 adds a new CSRemoIns to it when an event asks for a cutscene")]
    public nint RequestedRemosHead;

    [FieldOffset(0xD0)]
    [Source("list size beside its head")]
    public long RequestedRemoCount;

    [FieldOffset(0xD8)]
    [Source("constructor makes a CSRemoFactory")]
    public CSRemoFactory* Factory;

    [FieldOffset(0xE0)]
    public CSRemoMan_E0* Unk_E0;

    [FieldOffset(0x130)]
    public float Unk_130;

    [FieldOffset(0x134)]
    public float Unk_134;

    [FieldOffset(0x13C)]
    public float Unk_13C;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public uint Unk_148;

    /// <summary>
    /// Bit 1: CanSkip. The current cutscene may be skipped now (the skip checks and the skip request all need it)<br/>
    /// Bit 9: IsSkipRequested. The current cutscene is to be skipped (AABC90 sets it when the player skips, the update sets it when another player did)<br/>
    /// </summary>
    [FieldOffset(0x14C)]
    public ushort Flags_14C;
    public readonly bool CanSkip => (Flags_14C >> 1 & 1) != 0;
    public readonly bool IsSkipRequested => (Flags_14C >> 9 & 1) != 0;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x198)]
    public ulong Unk_198;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Points to a CS::CSRemoPreviewCtrl</summary>
    [FieldOffset(0x1C0)]
    [Source("constructor makes a CSRemoPreviewCtrl")]
    public nint PreviewCtrl;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x1D8)]
    public CSRemoMan_1D8* Unk_1D8;
}
