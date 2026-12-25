using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldWaypointManagerImp. Holds the waypoints and MSB points of the loaded maps</summary>
[GameClass("CS::CSWorldWaypointManagerImp", Vtable = 0x37B9388, Size = 0x188)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x188)]
public unsafe struct WorldWaypointMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Array of 8 waypoint containers, one per kind.</summary>
    [FieldOffset(0x8)]
    [Source("6423F0 takes the entry from the top 3 bits of the waypoint ID")]
    public nint WaypointsByKind;

    /// <summary>Not named yet. Seen: set to the result of 644550; compared with ; points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: returned by 6423E0 virtual CS::CSWorldWaypointManagerImp[18]; address passed as rcx to 653E163.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: set to the result of 653E163; points to an object: reads its +8 (UInt64); set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: set to the result of 653E163; points to an object: reads its +8 (UInt64); set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x104)]
    public byte Unk_104;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x110)]
    public byte Unk_110;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x111)]
    public byte Unk_111;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x112)]
    public byte Unk_112;

    /// <summary>Not named yet. Seen: set to 0.7f.</summary>
    [FieldOffset(0x114)]
    public float Unk_114;

    /// <summary>Not named yet. Seen: compared with WorldWaypointMan&lt;CS::CSWorldWaypointManagerImp&gt;+148; is an index into a table; used in sub with WorldWaypointMan&lt;CS::CSWorldWaypointManagerImp&gt;+148.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: compared with WorldWaypointMan&lt;CS::CSWorldWaypointManagerImp&gt;+140; sub WorldWaypointMan&lt;CS::CSWorldWaypointManagerImp&gt;+140.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;
}
