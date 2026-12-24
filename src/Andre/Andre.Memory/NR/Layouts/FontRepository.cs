using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FontRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded fonts</summary>
[GameClass("CS::FontRepositoryImp", Vtable = 0x2C91FE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct FontRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded fonts by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor C9F9F0 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
