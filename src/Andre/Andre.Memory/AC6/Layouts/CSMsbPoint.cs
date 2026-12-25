using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMsbPoint. Its size isn't known: the struct ends at the last field found. One point or region of a map (MSB), or one made up by the game</summary>
[GameClass("CS::CSMsbPoint", Vtable = 0x3AEFC00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSMsbPoint
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map file the point comes from.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 155CE20 stores it, 155E500 reads the point table of the map file through it, 155ECE0 its map ID")]
    public MsbResCap* Msb;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 1759EE1; set to argument r8.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>The point's entry in the map file; null for a point made by the game.</summary>
    [FieldOffset(0x18)]
    [Source("155CE20 takes it from the point table of the map file by index (1557A30); 155EB80 returns its type at +8")]
    public nint PointData;

    /// <summary>Data block of a point that is not in a map file; null for a point of the map.</summary>
    [FieldOffset(0x20)]
    [Source("155EED0 makes a block of 0x68 bytes here when there is no entry in a map file, 155FC10 frees it with its shape")]
    public nint OwnPointData;

    /// <summary>Map layers the point belongs to.</summary>
    [FieldOffset(0x28)]
    [Source("155CE20 turns the layer value of the point (+44) into it with C3F150")]
    public uint MapStudioLayer;

    /// <summary>Not named yet. Seen: returned by 157B760 virtual CS::CSMsbPointSound[70]; returned by 157AE00 virtual CS::CSMsbPointOcclusionPortal[70]; returned by 157A250 virtual CS::CSMsbPointOcclusionBox[70].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: set to a calculation with the result of 1557A30; returned by 157A4E0 virtual CS::CSMsbPointOcclusionBox[78]; returned by 157AF50 virtual CS::CSMsbPointOcclusionPortal[78].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;
}
