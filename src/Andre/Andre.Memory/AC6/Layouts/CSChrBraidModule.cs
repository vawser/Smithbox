using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrBraidModule. Hanging parts such as cables</summary>
[GameClass("CS::CSChrBraidModule", Vtable = 0x37EF7D8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrBraidModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Allocator of the list of parts to look at.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 795A00 stores the allocator in front of the head node; 795EC0 frees the nodes with it")]
    public nint RequestsAllocator;

    /// <summary>Head node of the list of hanging parts to look at in this update.</summary>
    [FieldOffset(0x18)]
    [Source("update 795EC0 goes through the nodes, casts a ray between the two dummy polygons of each, sets a material value to how far the ray gets, then empties the list")]
    public nint RequestsHead;

    /// <summary>Number of hanging parts in the list.</summary>
    [FieldOffset(0x20)]
    [Source("size of the list behind its head node; update 795EC0 sets it to 0 when it empties the list")]
    public ulong RequestCount;
}
