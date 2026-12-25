using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSNetManImp points to at 0xA8. It has no vtable, so the game doesn't tell its name. The player's own invasion: searches areas for targets, sends the request and joins the target's session</summary>
[GameClass("CS::CSNetManImp+A8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10A)]
public unsafe struct InvasionCtrl
{
    /// <summary>Kind of invasion that is running; 1, 3 and 4 are seen, 31 when none runs.</summary>
    [FieldOffset(0x0)]
    [Source("active checks A05220, A05240 and A05260 test it, 1DB320 looks it up in the multiplay type table")]
    public byte MultiplayType;

    /// <summary>Players that can be invaded, from the server.</summary>
    [FieldOffset(0x8)]
    [Source("CSBreakInTargetListJob fills the vector, BreakInRequestJob takes the targets from it")]
    public nint TargetsBegin;

    [FieldOffset(0x10)]
    [Source("end of the same vector")]
    public nint TargetsEnd;

    [FieldOffset(0x18)]
    [Source("vector end of storage")]
    public nint TargetsCapacityEnd;

    /// <summary>Not named yet. Seen: address passed as rcx to A04C40; add InvasionCtrl&lt;CS::CSNetManImp+A8&gt;+28; shr 1.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with InvasionCtrl&lt;CS::CSNetManImp+A8&gt;+30; inc; add InvasionCtrl&lt;CS::CSNetManImp+A8&gt;+20.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x30)]
    public uint Unk_30;

    /// <summary>Not named yet. Seen: compared with -1; address passed as rcx to A04240; passed as xmm0 to A015C0.</summary>
    [FieldOffset(0x38)]
    public Vector4 Unk_38;

    /// <summary>Not named yet. Seen: passed as xmm1 to A015C0; copied to another object.</summary>
    [FieldOffset(0x48)]
    public Vector4 Unk_48;

    /// <summary>Data for joining the target's session, as bytes.</summary>
    [FieldOffset(0x58)]
    [Source("BreakInAfterNotifyRecieveJob A0FBA0 copies the bytes from the server's notice, BreakInJoinSessionJob A043D0 joins with them")]
    public nint HostSessionDataBegin;

    [FieldOffset(0x60)]
    [Source("end of the same vector")]
    public nint HostSessionDataEnd;

    [FieldOffset(0x68)]
    [Source("vector end of storage")]
    public nint HostSessionDataCapacityEnd;

    /// <summary>Finds a new position when the invader asks to be moved.</summary>
    [FieldOffset(0x98)]
    [Source("constructor stores one here, A05170 uses it")]
    public CSBreakInRebreakInPosStep* RebreakInPosStep;

    /// <summary>Result of the last invasion; -70 before there is one, -87 when no target was found.</summary>
    [FieldOffset(0xA0)]
    [Source("BreakInAfterNotifyRecieveJob and the target list job store their result, A05770 turns it into the server log's code")]
    public int LastResult;

    [FieldOffset(0xA8)]
    [Source("first member of the vector at B0")]
    public nint SearchAreasAllocator;

    /// <summary>All areas of the wide search in random order. Each request takes a few, and the list is refilled after the last one.</summary>
    [FieldOffset(0xB0)]
    [Source("A05060 fills it again from a list in PlayerGameData and shuffles it (A05CC0), A05410 and A05770 empty it")]
    public nint SearchAreasBegin;

    [FieldOffset(0xB8)]
    [Source("end of the same vector")]
    public nint SearchAreasEnd;

    [FieldOffset(0xC0)]
    [Source("vector end of storage")]
    public nint SearchAreasCapacityEnd;

    /// <summary>Index of the area the next request starts with.</summary>
    [FieldOffset(0xC8)]
    [Source("A05060 moves it past the areas it takes, up to breakInRequestAreaCount usable ones per request")]
    public int NextSearchArea;

    /// <summary>Job that runs now, or null.</summary>
    [FieldOffset(0xD8)]
    [Source("A05410 stores the target search in it, 1CBA30 cancels it")]
    public nint SearchJob;

    /// <summary>0 idle, 1 searching, 3 target found and invading. 2 goes back to 1 at the next update; nothing was found that sets it.</summary>
    [FieldOffset(0xE0)]
    [Source("A05410 switches on it, A052E0 sets 1, A052D0 sets 3 after a successful BreakInRequestJob, A05310 sets 0")]
    public int State;

    /// <summary>State at the previous update.</summary>
    [FieldOffset(0xE4)]
    [Source("A05410 compares it with State to put SpEffect 541 on the player when searching or invading starts")]
    public int PreviousState;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xE8)]
    public nint FD4TimeTemplate_float;

    /// <summary>Seconds since the last search request.</summary>
    [FieldOffset(0xF0)]
    [Source("A06940 adds the frame time and compares it with NetworkParam.breakInRequestIntervalTimeSec")]
    public float SearchIntervalElapsed;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xF8)]
    public nint FD4TimeTemplate_float_F8;

    /// <summary>Seconds since the running request was sent; at the param's limit only that request is dropped.</summary>
    [FieldOffset(0x100)]
    [Source("A05410 zeroes it at every request, A06B70 drops the request at NetworkParam.breakInRequestTimeOutSec")]
    public float SearchElapsed;

    /// <summary>The play region of the last invasion search is one of the yellow costume regions.</summary>
    [FieldOffset(0x108)]
    [Source("65FCC0 passes the value D47B70 reads from PlayRegionParam.bYellowCostumeRegion through A05A80 and A05410, 65BC30 reads it through A05280")]
    public bool IsYellowCostumeRegion;

    /// <summary>Searches near and far instead of the player's own area only.</summary>
    [FieldOffset(0x109)]
    [Source("sign creation 65FCC0 passes it, A05410 then uses the list of areas")]
    public bool IsWideSearch;
}
