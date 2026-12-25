using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSessionQos</summary>
[GameClass("CS::CSSessionQos", Vtable = 0x2CA2360, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSSessionQos
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Part of the session manager that knows the platform library.</summary>
    [FieldOffset(0x8)]
    [Source("constructor DF7C30 stores its argument, the part at 48 of the session manager")]
    public nint SessionService;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint FD4Time;

    /// <summary>Connection measurements of one player.</summary>
    [FieldOffset(0x20)]
    [Source("destructor DF8220 frees three of these in a row")]
    public nint PlayerStats1;

    /// <summary>Connection measurements of one player.</summary>
    [FieldOffset(0x28)]
    [Source("second of the three DF8220 frees")]
    public nint PlayerStats2;

    /// <summary>Connection measurements of one player.</summary>
    [FieldOffset(0x30)]
    [Source("last of the three DF8220 frees")]
    public nint PlayerStats3;
}
