using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkAiPhysicsProxyListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjHkAiPhysicsProxyListener", Vtable = 0x2B70958)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct SprjHkAiPhysicsProxyListener
{
    [FieldOffset(0x0)]
    public hkaiPhysicsWorldListener Base;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Makes the silhouettes of physics bodies for the navmesh</summary>
    [FieldOffset(0x98)]
    [Source("FE5950 creates it, FE59E0 deletes it")]
    public CSHkAiSilhouetteGeneratorHelper* SilhouetteHelper;
}
