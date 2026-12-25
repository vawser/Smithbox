using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFlverDrawSystem</summary>
[GameClass("CS::CSFlverDrawSystem", Vtable = 0x3A7E1F0, Size = 0x11C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11C0)]
public unsafe struct CSFlverDrawSystem
{
    [FieldOffset(0x0)]
    public GXFlverDrawSystem Base;

    /// <summary>First of two files held for the draw system, released with it.</summary>
    [FieldOffset(0x1190)]
    [Source("130A3D0 gives it back to CSFile and clears it")]
    public nint LoadedFile0;

    [FieldOffset(0x1198)]
    [Source("130A3D0 gives it back to CSFile and clears it")]
    public nint LoadedFile1;

    /// <summary>First of three entries of the texture repository held by the draw system.</summary>
    [FieldOffset(0x11A0)]
    [Source("130A3D0 and 130ABB0 give it back to the texture repository; 130ABB0 then stores the new one")]
    public nint Texture0;

    [FieldOffset(0x11A8)]
    [Source("as Texture0, in 130A3D0 and 130ABB0")]
    public nint Texture1;

    [FieldOffset(0x11B0)]
    [Source("as Texture0, in 130A3D0 and 130ABB0")]
    public nint Texture2;
}
