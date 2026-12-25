using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGeomActivationFadeModule. Fades an asset in or out</summary>
[GameClass("CS::CSGeomActivationFadeModule", Vtable = 0x2C34580, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSGeomActivationFadeModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The asset.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 720800 is given the asset")]
    public CSWorldGeomIns* Owner;

    /// <summary>The running fade.</summary>
    [FieldOffset(0x10)]
    [Source("720880 deletes it")]
    public nint Fade;

    /// <summary>Fade that runs: 0 none, 1 in, 2 out.</summary>
    [FieldOffset(0x18)]
    [Source("720910 sets 1 for a fade in, 7209F0 sets 2 for a fade out, 720CC0 sets 0 at the end")]
    public byte FadeDirection;
}
