using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGeomActivationFadeModule. Fades an asset in or out</summary>
[GameClass("CS::CSGeomActivationFadeModule", Vtable = 0x2A8C5E8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSGeomActivationFadeModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The asset.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 6E4AA0")]
    public CSWorldGeomIns* Owner;

    /// <summary>The running fade.</summary>
    [FieldOffset(0x10)]
    [Source("constructor makes it and 6E4B50 deletes it")]
    public nint Fade;

    /// <summary>Fade that runs: 0 none, 1 in, 2 out.</summary>
    [FieldOffset(0x18)]
    [Source("6E4BC0 sets 1 for a fade in, 6E4CA0 sets 2 for a fade out")]
    public byte FadeDirection;
}
