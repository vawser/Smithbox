using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hkbScriptAssetLoader. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkbScriptAssetLoader", Vtable = 0x2D71120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct hkbScriptAssetLoader
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;
}
