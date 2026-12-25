using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::WorldAreaResBase points to at 0xB8. It has no vtable, so the game doesn't tell its name. Where the models that belong to it are drawn</summary>
[GameClass("CS::WorldAreaResBase+B8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ModelDrawHolder
{
    /// <summary>Render layer its models are drawn in</summary>
    [FieldOffset(0x0)]
    [Source("getter 12C3F50 returns it; 12C3A30 moves a model to it unless its caller asks for SecondDrawLayer")]
    public nint DrawLayer;

    /// <summary>Second render layer, for models that are asked to be drawn there</summary>
    [FieldOffset(0x8)]
    [Source("getter 12C3F70 returns it; 12C3A30 moves a model to it instead of DrawLayer when its caller asks for that")]
    public nint SecondDrawLayer;

    /// <summary>Which draw groups its models belong to</summary>
    [FieldOffset(0x10)]
    [Source("12C3FC0 stores 32 bytes here")]
    public fixed uint DrawMask[8];
}
