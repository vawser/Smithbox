using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MapRes. A map piece's files and its model</summary>
[GameClass("CS::MapRes", Vtable = 0x38D8DF8, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct MapRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map piece.</summary>
    [FieldOffset(0x8)]
    [Source("constructor C48520 stores its argument and reads the map block through it")]
    public MapIns* Owner;

    /// <summary>What the piece asks its files for: 0 nothing, 2 enough to show it, 3 all.</summary>
    [FieldOffset(0x10)]
    [Source("C44350 writes 0, 2 or 3; C48F50 loads the first set of files from 2 on for pieces that have it and the second set from 3 on, or from 2 on for the others")]
    public int WantedStep;

    /// <summary>Seconds in the current load step.</summary>
    [FieldOffset(0x14)]
    [Source("C48AB0 counts it up with the frame time while a load runs")]
    public float StepTime;

    /// <summary>
    /// Bit 1: IsFirstFileSetLoaded. The first set of files is loaded; enough to show the piece (C48F50 sets it when the files at +20 are ready and clears it when they go)<br/>
    /// Bit 2: IsSecondFileSetLoaded. The second set of files is loaded (C48F50 sets it when the files at +38 are ready and clears it when they go; C44350 takes either bit as enough)<br/>
    /// </summary>
    [FieldOffset(0x18)]
    public byte Flags_18;
    public readonly bool IsFirstFileSetLoaded => (Flags_18 >> 1 & 1) != 0;
    public readonly bool IsSecondFileSetLoaded => (Flags_18 >> 2 & 1) != 0;

    /// <summary>The model in the world; null while the piece has none.</summary>
    [FieldOffset(0x68)]
    [Source("C44350 hands visibility, fade and colour to it (10F5BA0, 10F5B00)")]
    public nint ModelInstance;
}
