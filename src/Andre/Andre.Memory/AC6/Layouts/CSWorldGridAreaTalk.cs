using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldGridAreaTalk. Its size isn't known: the struct ends at the last field found. Talk data of a map area made of tiles, which come and go</summary>
[GameClass("CS::CSWorldGridAreaTalk")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSWorldGridAreaTalk
{
    /// <summary>Head node of the map from map ID to the talk data of the block</summary>
    [FieldOffset(0x80)]
    [Source("17C14B0 walks the map from it and handles the block of each entry")]
    public nint Blocks;
}
