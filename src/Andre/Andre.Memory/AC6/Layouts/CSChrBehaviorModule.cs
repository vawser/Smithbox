using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrBehaviorModule. Runs the character's Havok behaviour graph</summary>
[GameClass("CS::CSChrBehaviorModule", Vtable = 0x37FF2D8, Size = 0x3C470)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C470)]
public unsafe struct CSChrBehaviorModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The character inside the Havok behaviour system, with its graph and variables.</summary>
    [FieldOffset(0x10)]
    [Source("7EA380 stores the new one, 7E9F90 frees it")]
    public nint BehaviorCharacter;

    /// <summary>Moves the character for the behaviour graph.</summary>
    [FieldOffset(0x18)]
    [Source("7EA380 creates it, 7E9F90 frees it")]
    public CSBehCharaProxyDriver* CharaProxyDriver;

    /// <summary>Not named yet. Seen: returned by 7E98C0 virtual CS::CSChrBehaviorModule[18].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 7E9A10 virtual CS::CSChrBehaviorModule[20].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: passed as r8 to 812890; passed as r8 to 8128D0; tested for 0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: set to a new object of 30h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 2921E60.</summary>
    [FieldOffset(0x39C88)]
    public CSChrBehaviorModule_39C88* Unk_39C88;

    /// <summary>Not named yet. Seen: set to a new object of 5C0h bytes; compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x39F18)]
    public CSChrBehaviorModule_39F18* Unk_39F18;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x39F20)]
    public float Unk_39F20;

    [FieldOffset(0x39F24)]
    public float Unk_39F24;

    [FieldOffset(0x39F28)]
    public float Unk_39F28;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x39F2C)]
    public float Unk_39F2C;

    [FieldOffset(0x39F30)]
    public uint Unk_39F30;

    /// <summary>Not named yet. Seen: passed as xmm1 to 8C9A90; set to 0.</summary>
    [FieldOffset(0x39F38)]
    public float Unk_39F38;

    /// <summary>Not named yet. Seen: passed as xmm0 to 8C9A90.</summary>
    [FieldOffset(0x39F40)]
    public Vector4 Unk_39F40;

    /// <summary>Not named yet. Seen: shl 4; inc; sub a calculation with a calculation with a calculation with a calculation with argument rcx.</summary>
    [FieldOffset(0x39FB8)]
    public ulong Unk_39FB8;

    [FieldOffset(0x39FC0)]
    public hkReferencedObject* hkReferencedObject;

    /// <summary>Not named yet. Seen: copied to CS::CSChrBehaviorModule+39FD0; changed by a calculation with itself (addss CS::CSChrBehaviorModule+39FCC); returned by 7EBC30.</summary>
    [FieldOffset(0x39FCC)]
    public float Unk_39FCC;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (mulss 0.8f); passed as xmm0 to 29213B0; mulss 0.8f.</summary>
    [FieldOffset(0x39FE4)]
    public float Unk_39FE4;

    /// <summary>Not named yet. Seen: set to a new object of 40h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::CSChrBehaviorModule+39FE8.</summary>
    [FieldOffset(0x39FE8)]
    public CSChrBehaviorModule_39FE8* Unk_39FE8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x39FF8)]
    public ulong Unk_39FF8;

    /// <summary>Not named yet. Seen: passed as xmm1 to 7055D0.</summary>
    [FieldOffset(0x3A048)]
    public float Unk_3A048;

    /// <summary>Not named yet. Seen: used in mulss with the result of 7E2B90.</summary>
    [FieldOffset(0x3A050)]
    public float Unk_3A050;

    /// <summary>Not named yet. Seen: passed as xmm1 to 7064D0.</summary>
    [FieldOffset(0x3A060)]
    public float Unk_3A060;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (mulss CS::CSChrBehaviorModule+3A068); set to a calculation with CS::CSChrBehaviorModule+3A050; passed as xmm2 to 33C1B0.</summary>
    [FieldOffset(0x3A068)]
    public float Unk_3A068;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x3A0A0)]
    public ulong Unk_3A0A0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x3A0A8)]
    public ulong Unk_3A0A8;

    [FieldOffset(0x3A2F8)]
    public uint Unk_3A2F8;

    [FieldOffset(0x3A2FC)]
    public uint Unk_3A2FC;

    [FieldOffset(0x3A300)]
    public uint Unk_3A300;

    [FieldOffset(0x3A304)]
    public uint Unk_3A304;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrBehaviorModule+3AF90); copied to another object.</summary>
    [FieldOffset(0x3AF90)]
    public float Unk_3AF90;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrBehaviorModule+3AF94).</summary>
    [FieldOffset(0x3AF94)]
    public float Unk_3AF94;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrBehaviorModule+3AF98).</summary>
    [FieldOffset(0x3AF98)]
    public float Unk_3AF98;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x3BD53)]
    public byte Unk_3BD53;

    /// <summary>Not named yet. Seen: compared with 0; compared with 3; compared with 2.</summary>
    [FieldOffset(0x3C3BC)]
    public uint Unk_3C3BC;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x3C3D0)]
    public byte Unk_3C3D0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x3C3D8)]
    public ulong Unk_3C3D8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x3C3E0)]
    public ulong Unk_3C3E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 60B50F5.</summary>
    [FieldOffset(0x3C400)]
    public ulong Unk_3C400;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x3C408)]
    public ulong Unk_3C408;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 60B50F5.</summary>
    [FieldOffset(0x3C430)]
    public ulong Unk_3C430;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x3C438)]
    public ulong Unk_3C438;
}
