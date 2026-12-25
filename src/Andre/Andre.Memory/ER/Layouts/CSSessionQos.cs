using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSessionQos</summary>
[GameClass("CS::CSSessionQos", Vtable = 0x2B9F928, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSSessionQos
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Part of the session manager that knows the platform library.</summary>
    [FieldOffset(0x8)]
    [Source("constructor CB88D0 stores its argument, the part at 48 of the session manager")]
    public nint SessionService;

    [FieldOffset(0x10)]
    public FD4Time FD4Time;

    /// <summary>Connection measurements of one player.</summary>
    [FieldOffset(0x20)]
    [Source("destructor CB8950 frees six of these in a row")]
    public nint PlayerStats1;

    /// <summary>Connection measurements of one player.</summary>
    [FieldOffset(0x28)]
    [Source("second of the six CB8950 frees")]
    public nint PlayerStats2;

    /// <summary>Connection measurements of one player.</summary>
    [FieldOffset(0x30)]
    [Source("third of the six CB8950 frees")]
    public nint PlayerStats3;

    /// <summary>Connection measurements of one player.</summary>
    [FieldOffset(0x38)]
    [Source("fourth of the six CB8950 frees")]
    public nint PlayerStats4;

    /// <summary>Connection measurements of one player.</summary>
    [FieldOffset(0x40)]
    [Source("fifth of the six CB8950 frees")]
    public nint PlayerStats5;

    /// <summary>Connection measurements of one player.</summary>
    [FieldOffset(0x48)]
    [Source("last of the six CB8950 frees")]
    public nint PlayerStats6;

    [FieldOffset(0x80)]
    public DLFileOutputStream DLFileOutputStream;
}
