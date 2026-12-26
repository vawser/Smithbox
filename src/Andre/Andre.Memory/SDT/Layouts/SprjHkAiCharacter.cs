using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkAiCharacter</summary>
[GameClass("NS_SPRJ::SprjHkAiCharacter", Vtable = 0x2B6C8B0, Size = 0x260)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x260)]
public unsafe struct SprjHkAiCharacter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    /// <summary>Not named yet. Seen: passed as rcx to FDA540; passed as rcx to FDB2B0; passed as rcx to FDAC90.</summary>
    [FieldOffset(0x210)]
    public ulong Unk_210;

    /// <summary>Not named yet. Seen: set to a pointer to hkBaseObject+0 (on hkaiCharacter); compared with 0; points to an object: reads its +A0 (UInt64).</summary>
    [FieldOffset(0x218)]
    public ulong Unk_218;

    /// <summary>Not named yet. Seen: set to the result of FCEB70 sets up or destroys NS_SPRJ::SprjHkAiPathFollowingBehavior; points to an object: reads its +0 (UInt64); points to an object: reads its +60 (UInt64).</summary>
    [FieldOffset(0x220)]
    public ulong Unk_220;

    /// <summary>Not named yet. Seen: returned by FCBCD0 virtual NS_SPRJ::SprjHkAiCharacter[78].</summary>
    [FieldOffset(0x228)]
    public ulong Unk_228;

    /// <summary>Not named yet. Seen: compared with a calculation with NS_SPRJ::SprjHkAiCharacter+238; add 3; set to NS_SPRJ::SprjHkAiCharacter+234.</summary>
    [FieldOffset(0x230)]
    public uint Unk_230;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjHkAiCharacter+230; compared with NS_SPRJ::SprjHkAiCharacter+230; add 3.</summary>
    [FieldOffset(0x234)]
    public uint Unk_234;

    /// <summary>Not named yet. Seen: compared with 1; set to 0.</summary>
    [FieldOffset(0x238)]
    public uint Unk_238;

    /// <summary>Not named yet. Seen: compared with 1; set to 0; set to 1.</summary>
    [FieldOffset(0x23C)]
    public uint Unk_23C;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (subss 0.0333f); set to the result of FCC950; subss 0.0333f.</summary>
    [FieldOffset(0x240)]
    public float Unk_240;

    /// <summary>Not named yet. Seen: divss argument xmm1.</summary>
    [FieldOffset(0x244)]
    public float Unk_244;

    [FieldOffset(0x248)]
    public float Unk_248;

    /// <summary>Not named yet. Seen: copied to hkaiAvoidanceProperties+1C; passed as xmm0 to an import.</summary>
    [FieldOffset(0x24C)]
    public float Unk_24C;

    /// <summary>Not named yet. Seen: passed as xmm3 to 19E5060; used in unpcklps with NS_SPRJ::SprjHkAiCharacter+250; unpcklps NS_SPRJ::SprjHkAiCharacter+250.</summary>
    [FieldOffset(0x250)]
    public float Unk_250;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x255)]
    public byte Unk_255;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x256)]
    public byte Unk_256;

    [FieldOffset(0x257)]
    public byte Unk_257;
}
