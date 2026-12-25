using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationExternalRigidArrayModifier</summary>
[GameClass("CS::CSFD4LocationExternalRigidArrayModifier", Vtable = 0x2B72030, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSFD4LocationExternalRigidArrayModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    /// <summary>Not named yet. Seen: passed as rcx to C6F840; passed as rcx to C6F9E0; set through B49F90 to argument rdx, by B46CC0 sets up or destroys CS::CSFD4LocationCarriageExternalRigidArrayModifier.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: points to an object: reads its +4 (UInt32); passed as r8 to C6F9E0; set to argument r8.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with CS::CSFD4LocationExternalRigidArrayModifier+7C; set to CS::CSFD4LocationExternalRigidArrayModifier+7C; set to -1.</summary>
    [FieldOffset(0x78)]
    public uint Unk_78;

    /// <summary>Not named yet. Seen: copied to CS::CSFD4LocationExternalRigidArrayModifier+78; compared with 2; compared with argument rdx.</summary>
    [FieldOffset(0x7C)]
    public uint Unk_7C;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (and -3); bits 2 tested; or 2.</summary>
    [FieldOffset(0x80)]
    public uint Unk_80;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (Packed128_Float32); passed as rdx to B51E40; passed as rdx to C6F9E0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;
}
