using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHitMtrlManImp. Replaces ground materials while it rains</summary>
[GameClass("CS::CSHitMtrlManImp", Vtable = 0x2A5DF78, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSHitMtrlMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>WeatherParam row the table was made for</summary>
    [FieldOffset(0x8)]
    [Source("picks the row of WeatherParam; the table is made again when it changes")]
    public short WeatherId;

    /// <summary>Replacement for each material id 0 to 99; the hundreds of a larger id are kept</summary>
    [FieldOffset(0x10)]
    [Source("100 numbers of 4 bytes, filled from replaceMateiralId_Rain where the weather makes the ground wet; 554E30 reads it by the material id modulo 100 and adds the hundreds back")]
    public nint RainMaterialIds;

    /// <summary>Not named yet. Seen: copied to CS::CSHitMtrlManImp+7C; copied to CS::CSHitMtrlManImp+1C; compared with 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Converter through which physics asks for the replaced material</summary>
    [FieldOffset(0x20)]
    [Source("made here and put in the global of its class")]
    public HitMtrlConv* MaterialConverter;
}
