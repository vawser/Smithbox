using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrGrabModule. Grabbing another character, or being grabbed</summary>
[GameClass("CS::CSChrGrabModule", Vtable = 0x3819560, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSChrGrabModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Handle of the character that holds this one; -1 is none.</summary>
    [FieldOffset(0x10)]
    [Source("899870 stores the grabber's handle in the module of the grabbed character; 898E00 sets it to -1")]
    public ulong GrabberHandle;

    /// <summary>Handle of the character this one holds; -1 is none.</summary>
    [FieldOffset(0x18)]
    [Source("899870 stores the handle of the character that was hit; 898E00 sets it to -1")]
    public ulong GrabbedHandle;

    /// <summary>How the held character is turned when it is attached.</summary>
    [FieldOffset(0x20)]
    [Source("899870 stores AtkParam.grabAttachDirType of the grab attack")]
    public byte AttachDirType;

    /// <summary>The character was held in the last update.</summary>
    [FieldOffset(0x21)]
    [Source("update 897980 stores at its end whether GrabberHandle is set")]
    public bool WasGrabbed;

    /// <summary>The character holds another one.</summary>
    [FieldOffset(0x22)]
    [Source("899870 sets it; update 897980 stores whether the grab goes on and lets go with 898E00 when it doesn't")]
    public bool IsGrabbing;

    /// <summary>Not named yet. Seen: set to a new object of D0h bytes; passed as rcx to 2921E60; passed as rdx to 2466F70.</summary>
    [FieldOffset(0x28)]
    public nint Unk_28;

    [FieldOffset(0x30)]
    public CSPersCam* PersCam;

    /// <summary>Not named yet. Seen: compared with argument rdx; points to an object: calls its virtual 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 18; points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Ties the held character to the one who holds it.</summary>
    [FieldOffset(0x48)]
    [Source("update 897980 makes an object of 150 bytes with 12F4690 and gives it to the grabbed character (12E2F50); it frees it when the grab ends")]
    public nint GrabConstraint;

    /// <summary>Not named yet. Seen: passed as rcx to 12C3D70; passed as rcx to 2921E60; tested for 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x58)]
    public byte Unk_58;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>
    /// Bit 1: IsNoGrabAttack. The last hit was no grab, so it grabbed nobody (897620 sets it when AtkParam.grabFlag isn't 1)<br/>
    /// Bit 2: IsOutsideGrabWindow. The last grab failed because the attacker's animation didn't allow one at that moment (897620 sets it when IsGrabWindow of the action flag module is off)<br/>
    /// Bit 3: IsAlreadyGrabbing. The last grab failed because one of the two is in a grab already (897620 sets it when either character holds or is held already)<br/>
    /// Bit 6: IsTargetImmune. The last grab failed because the target can't be grabbed (897620 sets it when 740620 finds NpcParam.isNoGrabReceive)<br/>
    /// Bit 7: HasTargetNoGrabModule. The last grab failed because the target has no part for being held (897620 sets it when the target has no grab module)<br/>
    /// </summary>
    [FieldOffset(0x74)]
    public byte Flags_74;
    public readonly bool IsNoGrabAttack => (Flags_74 >> 1 & 1) != 0;
    public readonly bool IsOutsideGrabWindow => (Flags_74 >> 2 & 1) != 0;
    public readonly bool IsAlreadyGrabbing => (Flags_74 >> 3 & 1) != 0;
    public readonly bool IsTargetImmune => (Flags_74 >> 6 & 1) != 0;
    public readonly bool HasTargetNoGrabModule => (Flags_74 >> 7 & 1) != 0;
}
