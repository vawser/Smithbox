using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSFgFgIns. Its size isn't known: the struct ends at the last field found. The generated face of a character: the face values and the FaceGen face made from them</summary>
[GameClass("NS_SPRJ::CSFgFgIns")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x22)]
public unsafe struct CSFgFgIns
{
    /// <summary>True until the thread was told to make the changed texture</summary>
    [FieldOffset(0x20)]
    [Source("E77E10 tells the face thread to make the texture when it is set")]
    public bool IsTextureChanged;

    /// <summary>True until all part models were told to take the changed shape</summary>
    [FieldOffset(0x21)]
    [Source("E77E10 tells the face thread to make the shape when it is set (991250); E73DD0 clears it once all part models were told")]
    public bool IsShapeChanged;
}
