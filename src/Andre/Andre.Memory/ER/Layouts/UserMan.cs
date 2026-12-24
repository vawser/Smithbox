using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::UserManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::UserManImp", Vtable = 0x2BFDE90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct UserMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;
}
