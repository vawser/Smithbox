using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::UserManImp</summary>
[GameClass("CS::UserManImp", Vtable = 0x2BFDE90, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct UserMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 10h; is an index into a table at CS::UserManImp+C; address passed as rdx to 1EBD430.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;
}
