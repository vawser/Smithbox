using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFlverDrawSystem</summary>
[GameClass("CS::CSFlverDrawSystem", Vtable = 0x2B738F0, Size = 0x1140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1140)]
public unsafe struct CSFlverDrawSystem
{
    [FieldOffset(0x0)]
    public GXFlverDrawSystem Base;

    /// <summary>First of two files held for the draw system, released with it.</summary>
    [FieldOffset(0x1110)]
    [Source("B55190 gives it back to CSFile and clears it")]
    public nint LoadedFile0;

    [FieldOffset(0x1118)]
    [Source("B55190 gives it back to CSFile and clears it")]
    public nint LoadedFile1;

    /// <summary>First of three entries of the texture repository held by the draw system.</summary>
    [FieldOffset(0x1120)]
    [Source("B55190 and B558C0 give it back to the texture repository; B558C0 then stores the new one")]
    public nint Texture0;

    [FieldOffset(0x1128)]
    [Source("as Texture0, in B55190 and B558C0")]
    public nint Texture1;

    [FieldOffset(0x1130)]
    [Source("as Texture0, in B55190 and B558C0")]
    public nint Texture2;
}
