using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ChrIns points to at 0x20. It has no vtable, so the game doesn't tell its name. What events forced on the character, kept for when it loads again</summary>
[GameClass("NS_SPRJ::ChrIns+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x151)]
public unsafe struct ChrSavedState
{
    /// <summary>Throw animation (deathblow or grab) that was playing; -1 none.</summary>
    [FieldOffset(0x20)]
    [Source("debug text \"Backup ThrowAnimId\"")]
    public int ThrowAnimId;

    /// <summary>Animation forced by an event; -1 none.</summary>
    [FieldOffset(0x24)]
    [Source("debug text \"Backup EventAnimId\"")]
    public int EventAnimId;

    /// <summary>Not named yet. Seen: copied to ChrSavedState&lt;NS_SPRJ::ChrIns+20&gt;+24 EventAnimId; tested for 0.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;

    /// <summary>Numbers added to the animation IDs.</summary>
    [FieldOffset(0x2C)]
    [Source("debug text \"Backup AnimIdOffset\" prints four")]
    public fixed int AnimIdOffsets[4];

    [FieldOffset(0x50)]
    [Source("debug text \"Backup Ragdoll state\"")]
    public int RagdollState;

    [FieldOffset(0x54)]
    [Source("debug text \"Backup Ragdoll ins state\"")]
    public int RagdollInsState;

    /// <summary>Array with the saved state of the ragdoll bodies.</summary>
    [FieldOffset(0x58)]
    [Source("debug text \"Backup Ragdoll param array\"")]
    public nint RagdollParams;

    [FieldOffset(0x60)]
    [Source("debug text \"Backup Ragdoll param size\"")]
    public int RagdollParamCount;

    [FieldOffset(0x64)]
    [Source("debug text \"Backup Ragdoll disable mask\"")]
    public uint RagdollDisableMask;

    [FieldOffset(0x68)]
    [Source("debug text \"Backup Use ragdoll parts disable map pose\"")]
    public bool IsRagdollDisabledPoseUsed;

    /// <summary>An event asks the AI to plan again.</summary>
    [FieldOffset(0x8B)]
    [Source("debug text \"Backup Do replaning\"")]
    public bool IsReplanRequested;

    /// <summary>An event asks the AI to forget all targets.</summary>
    [FieldOffset(0x8C)]
    [Source("debug text \"Backup Is remove all target\"")]
    public bool IsTargetClearRequested;

    /// <summary>NpcThinkParam row an event changes the AI to; -1 none.</summary>
    [FieldOffset(0x90)]
    [Source("debug text \"Backup Change Think Id\"")]
    public int NextThinkParamId;

    [FieldOffset(0x94)]
    [Source("debug text \"Backup Force Change Target handle\"")]
    public int ForcedTargetHandle;

    [FieldOffset(0x98)]
    [Source("debug text \"Backup Normal Change Target handle\"")]
    public int NextTargetHandle;

    [FieldOffset(0x9C)]
    [Source("debug text \"Backup event target handle\"")]
    public int EventTargetHandle;

    [FieldOffset(0xA0)]
    [Source("debug text \"Backup event add target handle\"")]
    public int AddedTargetHandle;

    /// <summary>Position an event sends the character to.</summary>
    [FieldOffset(0xB0)]
    [Source("debug text \"Backup Event Move Info\"")]
    public Vector3 EventMovePosition;

    /// <summary>Angles for EventMovePosition.</summary>
    [FieldOffset(0xC0)]
    [Source("debug text \"Backup Event Move Info\"")]
    public Vector3 EventMoveAngles;

    /// <summary>Distance from EventMovePosition at which it counts as reached (metres).</summary>
    [FieldOffset(0xCC)]
    [Source("debug text \"Backup Event Move Info\"")]
    public float EventMoveRadius;

    /// <summary>Values of the AI event requests, one for each slot.</summary>
    [FieldOffset(0xD0)]
    [Source("debug text \"Backup Event request slot\" prints four")]
    public fixed float EventRequests[4];

    [FieldOffset(0x150)]
    public byte Unk_150;
}
