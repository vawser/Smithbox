using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDlcImp</summary>
[GameClass("CS::CSDlcImp", Vtable = 0x2CC3D10, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSDlcImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSDlcPlatformImp_forSteam* DlcPlatformImp_forSteam;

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
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;
}
