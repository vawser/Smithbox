using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::UserManImp</summary>
[GameClass("CS::UserManImp", Vtable = 0x3B70540, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct UserMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 10h; is an index into a table at CS::UserManImp+C; address passed as rdx to 2923280.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;
}
