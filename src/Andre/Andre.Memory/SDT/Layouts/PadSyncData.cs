using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::PadManipulator points to at 0x350. It has no vtable, so the game doesn't tell its name. Message with position, movement and health of the player for other players. A leftover of multiplayer.</summary>
[GameClass("NS_SPRJ::PadManipulator+350")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2810)]
public unsafe struct PadSyncData
{
    /// <summary>Not named yet. Seen: address passed as rcx to 8D5DC0.</summary>
    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    /// <summary>Not named yet. Seen: xor PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+80; used in xor with PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+80; psrldq 8.</summary>
    [FieldOffset(0x80)]
    public Vector4 Unk_80;

    /// <summary>Not named yet. Seen: compared with argument rdx; set to PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+90.</summary>
    [FieldOffset(0x90)]
    public uint Unk_90;

    /// <summary>Not named yet. Seen: address passed as rcx to 8D5DC0; psrldq Ch; psrldq 8.</summary>
    [FieldOffset(0xF8)]
    public Vector4 Unk_F8;

    [FieldOffset(0x110)]
    public uint Unk_110;

    /// <summary>Not named yet. Seen: used in xor with PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+120; xor PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+120; used in pextrw with a calculation with PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+120.</summary>
    [FieldOffset(0x120)]
    public Vector4 Unk_120;

    /// <summary>Not named yet. Seen: compared with PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+130; compared with argument rdx; set to PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+130.</summary>
    [FieldOffset(0x130)]
    public uint Unk_130;

    /// <summary>Not named yet. Seen: address passed as rcx to 8D5E40.</summary>
    [FieldOffset(0x198)]
    public Vector4 Unk_198;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x1D8)]
    public byte Unk_1D8;

    /// <summary>Not named yet. Seen: copied to PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+28E0; compared with 1; tested for 0.</summary>
    [FieldOffset(0x1DC)]
    public uint Unk_1DC;

    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64).</summary>
    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt16); used in sub with PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+200; tested for 0.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    /// <summary>Not named yet. Seen: compared with PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+1F8; sub PadSyncData&lt;NS_SPRJ::PadManipulator+350&gt;+1F8; set to 0.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Position the character aims at</summary>
    [FieldOffset(0x27E4)]
    [Source("7EEB50 stores the position 9EFDB0 returns for the character")]
    public Vector3 AimPosition;

    /// <summary>True while the character is locked on to a target</summary>
    [FieldOffset(0x27F0)]
    [Source("7EEB50 copies it from 1070 of the character, the flag that makes 9EFDB0 return the lock-on position")]
    public bool IsLockedOn;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of NS_SPRJ::PadManipulator+350.</summary>
    [FieldOffset(0x2808)]
    public ulong Unk_2808;
}
