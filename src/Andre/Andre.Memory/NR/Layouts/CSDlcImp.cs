using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDlcImp</summary>
[GameClass("CS::CSDlcImp", Vtable = 0x2CC3D10, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSDlcImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The part that asks the platform which DLC are owned.</summary>
    [FieldOffset(0x8)]
    [Source("F4A0C0 creates it, F4AC70 and F4AD60 call it")]
    public CSDlcPlatformImp_forSteam* PlatformImp;

    /// <summary>1 for each DLC number that is installed.</summary>
    [FieldOffset(0x10)]
    [Source("F4B070 asks Steam for each entry; F4A420 (ApplyEventFlag) reads it")]
    public fixed byte InstalledDlc[50];

    /// <summary>True when the installed DLC should be checked again.</summary>
    [FieldOffset(0x42)]
    [Source("F4B070 checks the DLC again and clears it; FBC520")]
    public bool IsRecheckRequested;

    /// <summary>True when the title screen still has to show the message about DLC.</summary>
    [FieldOffset(0x43)]
    [Source("AA8860 and F4C870; F25AE0")]
    public bool IsChangeNoticePending;

    /// <summary>True once the DLC event flags were written.</summary>
    [FieldOffset(0x44)]
    [Source("F4A420 (ApplyEventFlag) sets it, F4B100 (ValidateEventFlag_forSteam) needs it")]
    public bool IsEventFlagApplied;

    /// <summary>0 = not mounted, 1 = mounted, 2 = a mounted DLC is gone.</summary>
    [FieldOffset(0x45)]
    [Source("F4B300 works only when it is not 1, F4B070 sets 2 when a DLC is gone")]
    public byte DlcState;

    [FieldOffset(0x48)]
    [Source("first member of the vector at 50")]
    public nint DlcCharacterIdsAllocator;

    /// <summary>First character number whose files are in the DLC archives, 4 bytes each.</summary>
    [FieldOffset(0x50)]
    [Source("F4B9F0 searches the sorted list for a character number; F4A670 and F4A700 to F4A760 then pick the archives ending in _dlc1")]
    public nint DlcCharacterIdsBegin;

    [FieldOffset(0x58)]
    [Source("end of the vector that starts at DlcCharacterIdsBegin")]
    public nint DlcCharacterIdsEnd;

    [FieldOffset(0x60)]
    [Source("vector end of storage")]
    public nint DlcCharacterIdsCapacityEnd;

    [FieldOffset(0x68)]
    [Source("first member of the vector at 70")]
    public nint DlcAssetIdsAllocator;

    /// <summary>First asset number whose files are in the DLC archives, 4 bytes each.</summary>
    [FieldOffset(0x70)]
    [Source("F4A520 searches the sorted list for an asset of kind 1; the asset file names of E1BF00, E1C1C0, E1C810 and E1CB20 use the answer")]
    public nint DlcAssetIdsBegin;

    [FieldOffset(0x78)]
    [Source("end of the vector that starts at DlcAssetIdsBegin")]
    public nint DlcAssetIdsEnd;

    [FieldOffset(0x80)]
    [Source("vector end of storage")]
    public nint DlcAssetIdsCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;
}
