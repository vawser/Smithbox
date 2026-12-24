using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehScriptAdapterImplement. Its size isn't known: the struct ends at the last field found. Connects the behavior scripts (HKS) with the game</summary>
[GameClass("CS::CSHkBehScriptAdapterImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSHkBehScriptAdapterImplement
{
    /// <summary>Function that answers env queries of behavior scripts</summary>
    [FieldOffset(0x10)]
    [Source("called by BFFAB0, the script function env")]
    public nint EnvCallback;

    /// <summary>Function that carries out act commands of behavior scripts</summary>
    [FieldOffset(0x18)]
    [Source("called by BFF9D0, the script function act")]
    public nint ActCallback;
}
