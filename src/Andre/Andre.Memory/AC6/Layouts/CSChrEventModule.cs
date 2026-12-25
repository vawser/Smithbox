using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrEventModule. Animations asked for by events</summary>
[GameClass("CS::CSChrEventModule", Vtable = 0x3806928, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSChrEventModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Animation an event asks for; -1 is none.</summary>
    [FieldOffset(0x28)]
    [Source("82D6C0 stores it, update 82D310 hands it to the behaviour module (7EAE50) and sets it back to -1")]
    public int RequestedAnimId;

    /// <summary>Second animation an event asks for; -1 is none.</summary>
    [FieldOffset(0x2C)]
    [Source("update 82D310 hands it to the behaviour module (7EAF20) after RequestedAnimId and sets it back to -1")]
    public int SecondRequestedAnimId;

    /// <summary>Not named yet. Seen: passed as r8 to 7EAE50; set to argument r8; set to 0.</summary>
    [FieldOffset(0x30)]
    public byte Unk_30;

    /// <summary>Not named yet. Seen: returned by 82D580 virtual CS::CSChrEventModule[18]; set to -1.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 82D5D0 virtual CS::CSChrEventModule[20]; set to argument xmm2; set to 0.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Not named yet. Seen: set to a new object of 14h bytes; points to an object: reads its +0 (UInt32); passed as rcx to 2921E60.</summary>
    [FieldOffset(0x48)]
    public nint Unk_48;
}
