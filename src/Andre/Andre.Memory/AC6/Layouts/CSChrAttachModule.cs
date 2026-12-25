using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrAttachModule. Keeps the character attached to another character or an asset</summary>
[GameClass("CS::CSChrAttachModule", Vtable = 0x37EBAC8, Size = 0x180)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct CSChrAttachModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The character is attached in the next update.</summary>
    [FieldOffset(0x10)]
    [Source("76E990 sets it; update 76F970 attaches the character and clears it")]
    public bool IsAttachRequested;

    /// <summary>The character is detached in the next update.</summary>
    [FieldOffset(0x11)]
    [Source("inferred: update 76F970 detaches the character with 770590 and clears it")]
    public bool IsDetachRequested;

    /// <summary>The character is attached to a character or asset.</summary>
    [FieldOffset(0x12)]
    [Source("update 76F970 sets it when it has attached the character and clears it after 770590")]
    public bool IsAttached;

    /// <summary>Dummy polygon of the target to attach to in the next update; below 0 is none.</summary>
    [FieldOffset(0x24)]
    [Source("update 76F970 hands it over for the target when it attaches the character and copies it to TargetDummyPoly; below 0 is left out")]
    public int RequestedTargetDummyPoly;

    /// <summary>Dummy polygon of this character to attach by in the next update; below 0 is none.</summary>
    [FieldOffset(0x28)]
    [Source("update 76F970 hands it over for the character itself and copies it to OwnDummyPoly; below 0 is left out")]
    public int RequestedOwnDummyPoly;

    /// <summary>Not named yet. Seen: returned by 76F0D0 virtual CS::CSChrAttachModule[38].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: add 70h.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: passed as r8 to 14BBE80; passed as r8 to 14BBDB0.</summary>
    [FieldOffset(0x88)]
    public uint Unk_88;

    /// <summary>Handle of the character or asset this one is attached to; -1 is none.</summary>
    [FieldOffset(0x110)]
    [Source("update 76F970 stores the handle of the other character or of the asset, 770590 sets it to -1; 76EFF0 returns it")]
    public ulong AttachedToHandle;

    /// <summary>Dummy polygon of the target this character is attached to; below 0 is none.</summary>
    [FieldOffset(0x118)]
    [Source("update 76F970 copies RequestedTargetDummyPoly into it, and back when it attaches the character again")]
    public int TargetDummyPoly;

    /// <summary>Dummy polygon of this character it is attached by; below 0 is none.</summary>
    [FieldOffset(0x11C)]
    [Source("update 76F970 copies RequestedOwnDummyPoly into it, and back when it attaches the character again")]
    public int OwnDummyPoly;

    /// <summary>Handle of the character this one was attached to a moment ago; -1 is none.</summary>
    [FieldOffset(0x160)]
    [Source("update 76F970 stores it with AttachedToHandle and sets it to -1 when RecentAttachTimer ends")]
    public ulong RecentAttachedToHandle;

    /// <summary>Time in seconds until RecentAttachedToHandle is forgotten.</summary>
    [FieldOffset(0x168)]
    [Source("update 76F970 sets it to 2 when it attaches the character to another character, to 0 for an asset, and counts it down while not attached")]
    public float RecentAttachTimer;
}
