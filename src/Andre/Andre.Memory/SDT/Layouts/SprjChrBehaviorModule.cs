using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrBehaviorModule. The Havok behaviour graph that animates the character</summary>
[GameClass("NS_SPRJ::SprjChrBehaviorModule", Vtable = 0x2A790A8, Size = 0xEB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEB0)]
public unsafe struct SprjChrBehaviorModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The character inside the Havok behaviour system, with its graph and variables.</summary>
    [FieldOffset(0x10)]
    [Source("B49D30 sets the variables of the graph through it")]
    public nint BehaviorCharacter;

    /// <summary>Not named yet. Seen: set to a pointer to hkBaseObject+0 (on NS_SPRJ::SprjBehaviorCharacterProxyDriver); passed as rcx to 1043CB0; copied to another object.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to a pointer to hkBaseObject+0 (on NS_SPRJ::CSBehRaycastInterface); passed as rcx to 16556D0; passed as rcx to 1041B60.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public SprjFD4LocationHkaPoseImporter* LocationHkaPoseImporter;

    /// <summary>Not named yet. Seen: address passed as r9 to 1042E00; address passed as rdx to 1042B30; address passed as r9 to 19E5060.</summary>
    [FieldOffset(0x870)]
    public uint Unk_870;

    /// <summary>Not named yet. Seen: passed as rcx to 2385780; address passed as rcx to 2385780.</summary>
    [FieldOffset(0x900)]
    public ulong Unk_900;

    /// <summary>Not named yet. Seen: passed as r8 to 2385780.</summary>
    [FieldOffset(0x910)]
    public ulong Unk_910;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x918)]
    public ulong Unk_918;

    [FieldOffset(0x930)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r8 to 181BE0.</summary>
    [FieldOffset(0x940)]
    public ulong Unk_940;

    /// <summary>Not named yet. Seen: passed as rcx to 181BE0; tested for 0; set to 0.</summary>
    [FieldOffset(0x948)]
    public ulong Unk_948;

    /// <summary>Not named yet. Seen: passed as rdx to 181BE0; set to 0.</summary>
    [FieldOffset(0x950)]
    public ulong Unk_950;

    /// <summary>Index in the behaviour graph of each variable the game sets, by the game's own number; -1 if the graph doesn't have it.</summary>
    [FieldOffset(0x980)]
    [Source("room up to the count at AF0; B438A0 fills it, B49D30 sets variables with it")]
    public fixed int VariableIndices[92];

    /// <summary>Used entries of VariableIndices.</summary>
    [FieldOffset(0xAF0)]
    [Source("B438A0 goes through as many entries of VariableIndices")]
    public long VariableIndexCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B494C0.</summary>
    [FieldOffset(0xB00)]
    public ulong Unk_B00;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrBehaviorModule+B10; passed as r8 to B271D0; used in sub with NS_SPRJ::SprjChrBehaviorModule+B18.</summary>
    [FieldOffset(0xB08)]
    public ulong Unk_B08;

    /// <summary>Not named yet. Seen: sub NS_SPRJ::SprjChrBehaviorModule+B08; set to 0.</summary>
    [FieldOffset(0xB18)]
    public ulong Unk_B18;

    /// <summary>Not named yet. Seen: used in mulss with NS_SPRJ::SprjChrBehaviorModule+B30; mulss NS_SPRJ::SprjChrBehaviorModule+B30.</summary>
    [FieldOffset(0xB30)]
    public Vector4 Unk_B30;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0xB44)]
    public ulong Unk_B44;

    /// <summary>Not named yet. Seen: mulss NS_SPRJ::SprjChrBehaviorModule+B50; used in mulss with NS_SPRJ::SprjChrBehaviorModule+B50.</summary>
    [FieldOffset(0xB50)]
    public Vector4 Unk_B50;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0xB64)]
    public ulong Unk_B64;

    /// <summary>Not named yet. Seen: used in mulss with NS_SPRJ::SprjChrBehaviorModule+B70; mulss NS_SPRJ::SprjChrBehaviorModule+B70.</summary>
    [FieldOffset(0xB70)]
    public Vector4 Unk_B70;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0xB84)]
    public ulong Unk_B84;

    /// <summary>Not named yet. Seen: used in mulss with NS_SPRJ::SprjChrBehaviorModule+B90; mulss NS_SPRJ::SprjChrBehaviorModule+B90.</summary>
    [FieldOffset(0xB90)]
    public Vector4 Unk_B90;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0xBA4)]
    public ulong Unk_BA4;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xBAC)]
    public ulong Unk_BAC;

    /// <summary>Not named yet. Seen: passed as rdx to FF29E0; set to 0.</summary>
    [FieldOffset(0xBB8)]
    public ulong Unk_BB8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xBC1)]
    public byte Unk_BC1;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xBC4)]
    public float Unk_BC4;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrBehaviorModule+EA0; set to 0.1f.</summary>
    [FieldOffset(0xBD8)]
    public float Unk_BD8;

    /// <summary>Not named yet. Seen: passed as xmm0 to B271D0; set to 0.3f.</summary>
    [FieldOffset(0xBDC)]
    public float Unk_BDC;

    /// <summary>Not named yet. Seen: passed as xmm0 to B271D0; set to 0.8f.</summary>
    [FieldOffset(0xBE0)]
    public float Unk_BE0;

    [FieldOffset(0xBF0)]
    public CSEasingValue EasingValue;

    [FieldOffset(0xC40)]
    public CSEasingValue EasingValue_C40;

    /// <summary>Not named yet. Seen: compared with a calculation with a calculation with a calculation with the result of 508730; set to 3F060A92h.</summary>
    [FieldOffset(0xC8C)]
    public ulong Unk_C8C;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xCB0)]
    public ulong Unk_CB0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xCB8)]
    public ulong Unk_CB8;

    /// <summary>Not named yet. Seen: set to 25f; set to 180f.</summary>
    [FieldOffset(0xCD0)]
    public float Unk_CD0;

    /// <summary>Not named yet. Seen: set to 180f; set to 10f.</summary>
    [FieldOffset(0xCD8)]
    public float Unk_CD8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2F29C0.</summary>
    [FieldOffset(0xCE0)]
    public ulong Unk_CE0;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (Packed128_UInt32); tested for 0; set to 0.</summary>
    [FieldOffset(0xCE8)]
    public ulong Unk_CE8;

    /// <summary>Not named yet. Seen: compared with -1; is an index into a table; tested for 0.</summary>
    [FieldOffset(0xD08)]
    public uint Unk_D08;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xD11)]
    public byte Unk_D11;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xD12)]
    public byte Unk_D12;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xD13)]
    public byte Unk_D13;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD14)]
    public byte Unk_D14;

    [FieldOffset(0xD20)]
    public Vector4 Unk_D20;

    [FieldOffset(0xD30)]
    public Vector4 Unk_D30;

    /// <summary>Not named yet. Seen: passed as xmm0 to B271D0.</summary>
    [FieldOffset(0xD40)]
    public Vector4 Unk_D40;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD50)]
    public byte Unk_D50;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xD51)]
    public byte Unk_D51;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 123F00.</summary>
    [FieldOffset(0xD58)]
    public ulong Unk_D58;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xD60)]
    public ulong Unk_D60;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0xD78)]
    public ulong Unk_D78;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64); passed as rcx to B4D4B0.</summary>
    [FieldOffset(0xD88)]
    public ulong Unk_D88;

    /// <summary>Allocator of the FixedBones list.</summary>
    [FieldOffset(0xD90)]
    [Source("DLVector: B3E770 frees the buffer with it")]
    public nint FixedBonesAllocator;

    /// <summary>First of the bone positions held for bones that the animation fixes in place.</summary>
    [FieldOffset(0xD98)]
    [Source("B4A270 fills it from the bone fixes of the action flags")]
    public nint FixedBonesBegin;

    /// <summary>Address after the last FixedBones entry.</summary>
    [FieldOffset(0xDA0)]
    [Source("DLVector: end of the used entries")]
    public nint FixedBonesEnd;

    /// <summary>Address after the last FixedBones entry there is room for.</summary>
    [FieldOffset(0xDA8)]
    [Source("DLVector: end of the buffer")]
    public nint FixedBonesCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4F4270.</summary>
    [FieldOffset(0xDB8)]
    public ulong Unk_DB8;

    /// <summary>Not named yet. Seen: set to the result of 4F5E50; set to 0.</summary>
    [FieldOffset(0xDC0)]
    public ulong Unk_DC0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4F4270.</summary>
    [FieldOffset(0xDE8)]
    public ulong Unk_DE8;

    /// <summary>Not named yet. Seen: set to the result of 4F5E50; set to 0.</summary>
    [FieldOffset(0xDF0)]
    public ulong Unk_DF0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xE18)]
    public byte Unk_E18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0xE20)]
    public ulong Unk_E20;

    /// <summary>Not named yet. Seen: set to the result of B4C9B0; compared with argument rdx; passed as rcx to B3CE60.</summary>
    [FieldOffset(0xE28)]
    public ulong Unk_E28;

    /// <summary>Not named yet. Seen: compared with argument rdx; passed as rdx to B3CE60; passed as rcx to 1C7130.</summary>
    [FieldOffset(0xE30)]
    public ulong Unk_E30;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xE40)]
    public ushort Unk_E40;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xE42)]
    public byte Unk_E42;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0xE48)]
    public ulong Unk_E48;

    /// <summary>Not named yet. Seen: set to the result of B4CE30; copied to another object; set to 0.</summary>
    [FieldOffset(0xE50)]
    public ulong Unk_E50;

    /// <summary>Not named yet. Seen: compared with 80h; sub 1; inc.</summary>
    [FieldOffset(0xE70)]
    public ulong Unk_E70;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xE78)]
    public ushort Unk_E78;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xE7A)]
    public byte Unk_E7A;

    /// <summary>Not named yet. Seen: passed as xmm1 to 5A7020; used in addps with NS_SPRJ::SprjChrBehaviorModule+E90.</summary>
    [FieldOffset(0xE80)]
    public Vector4 Unk_E80;

    /// <summary>Not named yet. Seen: addps NS_SPRJ::SprjChrBehaviorModule+E80.</summary>
    [FieldOffset(0xE90)]
    public Vector4 Unk_E90;

    /// <summary>Not named yet. Seen: passed as xmm3 to 5A7020; set to NS_SPRJ::SprjChrBehaviorModule+BD8; set to 0.</summary>
    [FieldOffset(0xEA0)]
    public float Unk_EA0;
}
