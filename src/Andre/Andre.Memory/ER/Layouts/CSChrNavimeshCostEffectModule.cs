using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrNavimeshCostEffectModule. Marks the area around the character on the navmesh, so that AI paths avoid it</summary>
[GameClass("CS::CSChrNavimeshCostEffectModule", Vtable = 0x2A3E258, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSChrNavimeshCostEffectModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>The character marks nothing.</summary>
    [FieldOffset(0xC0)]
    [Source("function 458510 sets it while a special effect with state info 354 is active")]
    public bool IsMarkingDisabled;

    /// <summary>Time in seconds until the mark is removed.</summary>
    [FieldOffset(0xC4)]
    [Source("function 458510 counts it down from 1 while IsMarkingDisabled is set")]
    public float DisableTimer;

    /// <summary>
    /// Shape cut out of the navmesh.<br/>
    /// Points to a hkaiPointCloudSilhouetteGenerator<br/>
    /// </summary>
    [FieldOffset(0xC8)]
    [Source("constructor, handed to the AI world")]
    public nint SilhouetteGenerator;
}
