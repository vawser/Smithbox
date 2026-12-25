using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSGparamIdLerper. Blends from one set of scene settings to another over some seconds.</summary>
[GameClass("CS::CSGparamIdLerper", Vtable = 0x3A2AE58, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSGparamIdLerper
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Id of the settings that are blended to.</summary>
    [FieldOffset(0x10)]
    [Source("1320CD0 stores the wanted id; 1320E10 copies it to FromGparamId when the blend is over")]
    public int ToGparamId;

    /// <summary>Id of the settings the blend started from.</summary>
    [FieldOffset(0x18)]
    [Source("1320CD0 keeps the id shown before; 1320E10")]
    public int FromGparamId;

    /// <summary>Part of the blend still to come, from 1 down to 0.</summary>
    [FieldOffset(0x20)]
    [Source("1320CD0 sets 1; 1320E10 lowers it each frame until it is 0")]
    public float RemainingRatio;

    /// <summary>Seconds the blend takes.</summary>
    [FieldOffset(0x24)]
    [Source("1320CD0 stores the seconds it is given, NerveLoad_GParamChangeTime among others; 1320E10 divides the frame time by it")]
    public float BlendTime;
}
