using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkAiPhysicsProxyListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiPhysicsProxyListener", Vtable = 0x2C99FC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSHkAiPhysicsProxyListener
{
    [FieldOffset(0x0)]
    public hkaiPhysicsWorldListener Base;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); passed as rcx to D3C8B0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Makes the silhouettes of physics bodies for the navmesh</summary>
    [FieldOffset(0x98)]
    [Source("D3D050 deletes it")]
    public CSHkAiSilhouetteGeneratorHelper* SilhouetteHelper;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
