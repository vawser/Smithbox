using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHitMtrlManImp. Replaces ground materials while it rains</summary>
[GameClass("CS::CSHitMtrlManImp", Vtable = 0x2C23278, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSHitMtrlMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>WeatherParam row the table was made for</summary>
    [FieldOffset(0x8)]
    [Source("566C10 picks the row of WeatherParam by it; 566B70 makes the table again when it changes")]
    public short WeatherId;

    /// <summary>Replacement for each material id 0 to 99; the hundreds of a larger id are kept</summary>
    [FieldOffset(0x10)]
    [Source("constructor 566890 allocates 190h bytes; 566C10 fills 100 numbers from HitMtrlParam.replaceMateiralId_Rain where WeatherParam.WetTime is over 0; 566A20 reads it")]
    public nint RainMaterialIds;

    /// <summary>Not named yet. Seen: copied to CS::CSHitMtrlManImp+1C; returned by 566B70; passed as xmm0 to 63D540 reads CalcCorrectGraph.stageMaxVal0.</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;

    /// <summary>Converter through which physics asks for the replaced material</summary>
    [FieldOffset(0x20)]
    [Source("constructor 566890 stores it and puts it in the global of its class")]
    public HitMtrlConv* MaterialConverter;
}
