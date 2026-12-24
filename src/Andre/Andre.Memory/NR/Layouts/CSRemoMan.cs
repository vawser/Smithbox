using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRemoMan. Loads and plays cutscenes one after another.</summary>
[GameClass("CS::CSRemoMan", Vtable = 0x2C809D0, Size = 0x200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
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
    [Source("same use as in ER, function BD3450")]
    public nint RequestedRemosHead;

    [FieldOffset(0xD0)]
    [Source("list size beside its head")]
    public long RequestedRemoCount;

    [FieldOffset(0xD8)]
    public CSRemoMan_D8* Unk_D8;

    [FieldOffset(0xE0)]
    public CSRemoFactory* RemoFactory;

    [FieldOffset(0xE8)]
    public CSSyncTimingSendReceiver* SyncTimingSendReceiver;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public CSRemoFactory* RemoFactory_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x164)]
    public float Unk_164;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x170)]
    public float Unk_170;

    /// <summary>
    /// Bit 1: CanSkip. The current cutscene may be skipped now (the skip checks and the skip request all need it)<br/>
    /// Bit 9: IsSkipRequested. The current cutscene is to be skipped (BD5710 sets it when the player skips, the update sets it when another player did)<br/>
    /// </summary>
    [FieldOffset(0x178)]
    public ushort Flags_178;
    public readonly bool CanSkip => (Flags_178 >> 1 & 1) != 0;
    public readonly bool IsSkipRequested => (Flags_178 >> 9 & 1) != 0;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x198)]
    public ulong Unk_198;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>Points to a CS::CSRemoPreviewCtrl</summary>
    [FieldOffset(0x1F0)]
    [Source("constructor makes a CSRemoPreviewCtrl")]
    public nint PreviewCtrl;
}
