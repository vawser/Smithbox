using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehScriptAssetLoader. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehScriptAssetLoader", Vtable = 0x2B8F350)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSHkBehScriptAssetLoader
{
    [FieldOffset(0x0)]
    public hkbScriptAssetLoader Base;
}
