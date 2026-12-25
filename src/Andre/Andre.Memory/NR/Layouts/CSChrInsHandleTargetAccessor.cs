using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrInsHandleTargetAccessor. Gives the target of a bullet or action from the handle of a character</summary>
[GameClass("CS::CSChrInsHandleTargetAccessor", Vtable = 0x2C040F8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrInsHandleTargetAccessor
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with -1; address passed as rcx to 63FF80; address passed as rdx to 518F30.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with 0; returned by 2DF960 virtual CS::CSChrInsHandleTargetAccessor[130]; set to 0.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>Not named yet. Seen: bits 1 tested; or a calculation with a calculation with the result of E95840; and FDh.</summary>
    [FieldOffset(0x40)]
    public byte Unk_40;

    /// <summary>Not named yet. Seen: copied to another object; set to -1.</summary>
    [FieldOffset(0x44)]
    public uint Unk_44;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x48)]
    public float Unk_48;

    /// <summary>Added to the position of the target</summary>
    [FieldOffset(0x50)]
    [Source("2DE900 adds it to the position of the character the handle finds")]
    public Vector4 TargetOffset;
}
