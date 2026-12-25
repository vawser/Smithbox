using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldPlayAreaManagerImp. Its size isn't known: the struct ends at the last field found. The Night's Tide: the closing circle on the map, its clock and phases, the wall, sounds and damage effect at its edge, and the fixed area used instead of it on some maps.</summary>
[GameClass("CS::WorldPlayAreaManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x64A)]
public unsafe struct WorldPlayAreaManager
{
    /// <summary>The object that works out where the circles go.</summary>
    [FieldOffset(0x0)]
    [Source("6917C0 runs 6879E0 and 687850 on it and takes the finished circles from it")]
    public nint CirclePlacer;

    /// <summary>Random seed the circles of this session were placed with.</summary>
    [FieldOffset(0x8)]
    [Source("68C6B0 copies it from GameMan+B54 and hands it to the task that places the circles")]
    public uint CircleSeed;

    /// <summary>ID of the map pattern the circles belong to.</summary>
    [FieldOffset(0xC)]
    [Source("68C6B0 and 68DBC0 copy it from GameMan+B48 or B4C, the row that 6AD3E0 looks up")]
    public int MapPatternId;

    /// <summary>Start pattern the circles were placed with.</summary>
    [FieldOffset(0x10)]
    [Source("68C6B0 copies it from GameMan+B5C, 6917C0 stores it with the finished circles, 68C990 takes it back")]
    public int StartPatternId;

    /// <summary>Which set of rows the placement of the circles uses.</summary>
    [FieldOffset(0x14)]
    [Source("inferred: 68C6B0 stores a value of the matching (0, 1 or 2); 68FB80 adds 10 to the rows it uses for 2")]
    public byte PlacementVariant;

    /// <summary>Not named yet. Seen: passed as r9 to 68FB80; set to 0.</summary>
    [FieldOffset(0x15)]
    public byte Unk_15;

    /// <summary>Seed of the placement that is running.</summary>
    [FieldOffset(0x18)]
    [Source("68C6B0 copies CircleSeed here; 6917C0 hands it to both placement tasks")]
    public uint PlacementSeed;

    /// <summary>PlayAreaCreateParam row of Day 1 in the placement that is running, -1 for none.</summary>
    [FieldOffset(0x1C)]
    [Source("68C6B0 copies the first value of the map pattern; 6917C0 starts the first placement with it; looked up in PlayAreaCreateParam")]
    public int Day1PlayAreaId;

    /// <summary>PlayAreaCreateParam row of Day 2 in the placement that is running, -1 for none.</summary>
    [FieldOffset(0x20)]
    [Source("68C6B0 copies the second value of the map pattern; 6917C0 starts the second placement with it")]
    public int Day2PlayAreaId;

    /// <summary>The finished circles are not handed on to the rest of the game.</summary>
    [FieldOffset(0x24)]
    [Source("inferred: 6917C0 doesn't copy the finished circles to the shared place while it is set, 68C6B0 clears it")]
    public bool KeepsResultLocal;

    /// <summary>Progress of the circle placement: 0 none, 1 requested, 2 placing Day 1, 3 placing Day 2, 4 done and about to be published.</summary>
    [FieldOffset(0x2C)]
    [Source("6917C0 switches on it")]
    public byte PlacementState;

    /// <summary>The circles of both days are known.</summary>
    [FieldOffset(0x2D)]
    [Source("6917C0 and 68C990 set it once all circles are known; 691470 does nothing without it")]
    public bool HasCircles;

    /// <summary>Event flag of the Day 1 play area, set when the map is entered.</summary>
    [FieldOffset(0x30)]
    [Source("68C990 copies PlayAreaCreateParam.day1Flag and sets that flag")]
    public int Day1EventFlagId;

    /// <summary>Event flag of the Day 2 play area, set when the map is entered.</summary>
    [FieldOffset(0x34)]
    [Source("68C990 copies PlayAreaCreateParam.day2Flag and sets that flag")]
    public int Day2EventFlagId;

    /// <summary>Day 1: the circle before the first shrinking.</summary>
    [FieldOffset(0x38)]
    [Source("6917C0 fills it from the first placement")]
    public PlayAreaCircle Day1Circle0;

    /// <summary>Day 1: the circle after the first shrinking.</summary>
    [FieldOffset(0x58)]
    [Source("6917C0 fills it from the first placement")]
    public PlayAreaCircle Day1Circle1;

    /// <summary>Day 1: the last circle, where the Night Boss is fought.</summary>
    [FieldOffset(0x78)]
    [Source("6917C0 fills it from the first placement")]
    public PlayAreaCircle Day1Circle2;

    /// <summary>Day 2: the circle before the first shrinking.</summary>
    [FieldOffset(0x98)]
    [Source("6917C0 fills it from the second placement")]
    public PlayAreaCircle Day2Circle0;

    /// <summary>Day 2: the circle after the first shrinking.</summary>
    [FieldOffset(0xB8)]
    [Source("6917C0 fills it from the second placement")]
    public PlayAreaCircle Day2Circle1;

    /// <summary>Day 2: the last circle, where the Night Boss is fought.</summary>
    [FieldOffset(0xD8)]
    [Source("6917C0 fills it from the second placement")]
    public PlayAreaCircle Day2Circle2;

    /// <summary>Clock of the Night's Tide in milliseconds, apart from the time of day of the world.</summary>
    [FieldOffset(0xF8)]
    [Source("698430 adds the frame time to it; hour, minute and second are read from this pair")]
    public long CurrentTime;

    /// <summary>The same time in bits: hour 34-38, minute 39-44, second 45-50.</summary>
    [FieldOffset(0x100)]
    [Source("hour, minute and second are shifted out of it everywhere")]
    public ulong CurrentTimePacked;

    /// <summary>Time at the previous update.</summary>
    [FieldOffset(0x108)]
    [Source("698430 copies the current time here before advancing it")]
    public long PreviousTime;

    /// <summary>Packed form of the time at the previous update.</summary>
    [FieldOffset(0x110)]
    [Source("698430 copies the packed current time here before advancing it")]
    public ulong PreviousTimePacked;

    /// <summary>In-game seconds per real second at the moment.</summary>
    [FieldOffset(0x118)]
    [Source("698430 multiplies the frame time by it; 6987B0 changes it to catch up with the host")]
    public float TimeScale;

    /// <summary>Normal in-game seconds per real second.</summary>
    [FieldOffset(0x11C)]
    [Source("68B130 reads GameSystemCommonParam (default 96) or the property Game.PlayAreaTime.TimeScale; 6987B0 returns TimeScale to it")]
    public float BaseTimeScale;

    /// <summary>Seconds since the host last sent the time to the other players.</summary>
    [FieldOffset(0x120)]
    [Source("6987B0 counts it up for the host, sends the time at 15 and takes 15 off")]
    public float TimeSyncTimer;

    /// <summary>Hour the clock is set to at the next update, -1 for none.</summary>
    [FieldOffset(0x124)]
    [Source("698430 sets the clock from it, then writes -1; 6987B0 fills it from the time the host sent")]
    public int RequestedHour;

    /// <summary>Minute the clock is set to at the next update, -1 for none.</summary>
    [FieldOffset(0x128)]
    [Source("used with RequestedHour in 698430")]
    public int RequestedMinute;

    /// <summary>Second the clock is set to at the next update, -1 for none.</summary>
    [FieldOffset(0x12C)]
    [Source("used with RequestedHour in 698430")]
    public int RequestedSecond;

    /// <summary>The clock advances in this update.</summary>
    [FieldOffset(0x130)]
    [Source("698430 works it out at every update and advances the clock only with it")]
    public bool IsTimeRunning;

    /// <summary>Must be set again for every update, or the clock stands still.</summary>
    [FieldOffset(0x131)]
    [Source("C35830 sets it; 698430 stops the clock without it and clears it at every update")]
    public bool AllowTimeProgress;

    /// <summary>Stops the clock for one update.</summary>
    [FieldOffset(0x132)]
    [Source("68E050 sets it; 698430 stops the clock with it and clears it at every update")]
    public bool StopTimeRequest;

    /// <summary>Hour of the world clock after the change to Day 2.</summary>
    [FieldOffset(0x135)]
    [Source("68C1B0 copies GameSystemCommonParam.ingameStartHour; 696170 sets the time of day of the world from it")]
    public byte DayChangeWorldHour;

    /// <summary>Minute of the world clock after the change to Day 2.</summary>
    [FieldOffset(0x136)]
    [Source("68C1B0 copies GameSystemCommonParam.ingameStartMinute")]
    public byte DayChangeWorldMinute;

    /// <summary>Second of the world clock after the change to Day 2.</summary>
    [FieldOffset(0x137)]
    [Source("68C1B0 sets 0; 696170 hands it to the world clock")]
    public byte DayChangeWorldSecond;

    /// <summary>Hour of the Night's Tide clock after the change to Day 2.</summary>
    [FieldOffset(0x138)]
    [Source("68C1B0 copies GameSystemCommonParam+2D0 or Game.PlayAreaTime.GameStartHour; 696170 sets the clock from it")]
    public byte DayChangeHour;

    /// <summary>Minute of the Night's Tide clock after the change to Day 2.</summary>
    [FieldOffset(0x139)]
    [Source("68C1B0 copies GameSystemCommonParam+2D1 or Game.PlayAreaTime.GameStartMinute")]
    public byte DayChangeMinute;

    /// <summary>Second of the Night's Tide clock after the change to Day 2.</summary>
    [FieldOffset(0x13A)]
    [Source("68C1B0 sets 0; 696170 hands it to the clock")]
    public byte DayChangeSecond;

    /// <summary>Asks for the change from Day 1 to Day 2.</summary>
    [FieldOffset(0x140)]
    [Source("EMEVD 2003[89] Reset Time of Day sets it through 68C1B0; 696170 clears it and starts the change")]
    public bool DayChangeRequest;

    /// <summary>Change from Day 1 to Day 2: 0 none, 1 the old circle fades out while the world clock runs on to its new time, 2 the circles of Day 2 were loaded in this update.</summary>
    [FieldOffset(0x144)]
    [Source("696170 switches on it and waits for the fast-forward of WorldAreaTime")]
    public byte DayChangeState;

    /// <summary>Seconds of the fade at the change of day.</summary>
    [FieldOffset(0x148)]
    [Source("696170 counts it up to 8 while the circle fades out and down to 0 after that")]
    public float DayChangeTimer;

    /// <summary>Visibility of the circle: 1 fully visible, 0 gone.</summary>
    [FieldOffset(0x14C)]
    [Source("696170 sets it to 1 - DayChangeTimer / 8 and hands it to the renderer")]
    public float CircleOpacity;

    /// <summary>Opacity below which the Night's Tide stops hurting during the change of day.</summary>
    [FieldOffset(0x150)]
    [Source("696170 counts players as inside while CircleOpacity is not above it during the change of day; constructor sets 0.35")]
    public float DamageMinOpacity;

    /// <summary>Circle in use: 0 first circle, 1 first shrinking and after, 2 second shrinking and after, -1 no circle.</summary>
    [FieldOffset(0x154)]
    [Source("696170 finds it from the clock and the times of the circles")]
    public sbyte Phase;

    /// <summary>Phase at the previous update.</summary>
    [FieldOffset(0x155)]
    [Source("68E060 copies Phase here at the end of the update")]
    public sbyte PreviousPhase;

    /// <summary>Day of the circles in use: 0 Day 1, 1 Day 2.</summary>
    [FieldOffset(0x156)]
    [Source("696170 copies it from the circles it takes into use")]
    public byte DayIndex;

    /// <summary>Drops the circles in use at the next update, so that the pending ones take over.</summary>
    [FieldOffset(0x157)]
    [Source("691470 and 68C990 set it when new circles wait; 696170 then drops the current ones")]
    public bool ResetRequest;

    /// <summary>A circle is in force. CircleCenter and CircleRadius are only valid with it.</summary>
    [FieldOffset(0x159)]
    [Source("696170 sets it when the centre could be placed in the loaded world")]
    public bool IsCircleActive;

    /// <summary>The circle is shrinking right now.</summary>
    [FieldOffset(0x15A)]
    [Source("696170 sets it while the time is between the start and the end of a shrinking")]
    public bool IsShrinking;

    /// <summary>Phase changed in this update.</summary>
    [FieldOffset(0x15B)]
    [Source("696170 sets it when Phase differs from PreviousPhase; 68E060 clears it")]
    public bool PhaseChanged;

    /// <summary>The day changed in this update.</summary>
    [FieldOffset(0x15C)]
    [Source("696170 sets it when the circles of Day 2 were loaded; 68E060 clears it")]
    public bool DayChanged;

    /// <summary>A shrinking began or ended in this update.</summary>
    [FieldOffset(0x15D)]
    [Source("696170 sets it when IsShrinking changes or the circles are reset; 68E060 clears it")]
    public bool ShrinkStateChanged;

    /// <summary>The manager has what it needs and is updating.</summary>
    [FieldOffset(0x15E)]
    [Source("68E060 sets it when the files are loaded and no placement runs, and does nothing else before that")]
    public bool IsReady;

    /// <summary>The players have entered the map.</summary>
    [FieldOffset(0x15F)]
    [Source("68C990 (OnMapEnter) sets it; 698C90 and 6987B0 test it")]
    public bool HasEnteredMap;

    /// <summary>An ellipse that does not move is in force instead of the circle.</summary>
    [FieldOffset(0x160)]
    [Source("698C90 sets and clears it; the update uses the FixedArea fields instead of the circle with it")]
    public bool IsFixedAreaActive;

    /// <summary>No Night's Tide in this session.</summary>
    [FieldOffset(0x161)]
    [Source("68DBC0 sets it on m60 in one play mode and with map pattern 810000; 68C990 takes no circles into use with it")]
    public bool DisableCircles;

    /// <summary>The map being played is m60.</summary>
    [FieldOffset(0x162)]
    [Source("68DBC0 sets it when the area number of the map is 60; 68C990 does nothing else without it")]
    public bool IsOpenWorldMap;

    /// <summary>The circles of Day 2 were loaded to catch up with the host; happens only once.</summary>
    [FieldOffset(0x163)]
    [Source("6987B0 sets it when it loads the circles of Day 2 because the host is already in Day 2")]
    public bool IsDay2Synced;

    /// <summary>Request for the fixed area: 0 none, 1 turn on, 2 turn off.</summary>
    [FieldOffset(0x164)]
    [Source("698C90 carries it out and clears it")]
    public byte FixedAreaRequest;

    /// <summary>World position of the main player.</summary>
    [FieldOffset(0x170)]
    [Source("68E060 copies the position of the main player at every update")]
    public Vector4 PlayerPosition;

    /// <summary>World position of the camera.</summary>
    [FieldOffset(0x180)]
    [Source("68E060 copies the position from the camera matrix at every update; the player's position without a camera")]
    public Vector4 CameraPosition;

    /// <summary>First circle of the day being played.</summary>
    [FieldOffset(0x190)]
    [Source("696170 copies the pending circle here")]
    public PlayAreaCircle Circle0;

    /// <summary>Circle after the first shrinking of the day being played.</summary>
    [FieldOffset(0x1B0)]
    [Source("696170 copies the pending circle here")]
    public PlayAreaCircle Circle1;

    /// <summary>Last circle of the day being played.</summary>
    [FieldOffset(0x1D0)]
    [Source("696170 copies the pending circle here; 68B9F0 gives its centre and radius to the respawn search")]
    public PlayAreaCircle Circle2;

    /// <summary>First circle that waits to be taken into use.</summary>
    [FieldOffset(0x1F0)]
    [Source("691470 and 68C990 copy the circles of a day here; 696170 moves them to Circle0 and clears this")]
    public PlayAreaCircle PendingCircle0;

    /// <summary>Second circle that waits to be taken into use.</summary>
    [FieldOffset(0x210)]
    [Source("691470 and 68C990 copy it; 696170 moves it to Circle1")]
    public PlayAreaCircle PendingCircle1;

    /// <summary>Last circle that waits to be taken into use.</summary>
    [FieldOffset(0x230)]
    [Source("691470 and 68C990 copy it; 696170 moves it to Circle2")]
    public PlayAreaCircle PendingCircle2;

    /// <summary>World position of the centre of the area at this moment.</summary>
    [FieldOffset(0x250)]
    [Source("696170 stores the centre between the two circles; 698C90 the centre of the fixed area")]
    public Vector4 CircleCenter;

    /// <summary>Radius in metres of the circle at this moment, 0 without a circle.</summary>
    [FieldOffset(0x260)]
    [Source("696170 stores the radius between the two circles; players further away than it are outside")]
    public float CircleRadius;

    /// <summary>Width in metres of the fixed area.</summary>
    [FieldOffset(0x264)]
    [Source("698C90 hands it to the inside test 691020; half of it is used as radius")]
    public float FixedAreaWidth;

    /// <summary>Depth in metres of the fixed area.</summary>
    [FieldOffset(0x268)]
    [Source("698C90 hands it to the inside test 691020; half of it is used as radius")]
    public float FixedAreaDepth;

    /// <summary>Rotation of the fixed area in degrees.</summary>
    [FieldOffset(0x26C)]
    [Source("multiplied by pi / 180 and used to turn the points of the ellipse")]
    public float FixedAreaAngle;

    /// <summary>First part (AA) of the map ID the centre is relative to.</summary>
    [FieldOffset(0x270)]
    [Source("698C90 builds the map ID of the centre from it; constructor sets 60")]
    public byte FixedAreaMapAreaNo;

    /// <summary>Second part (BB) of the map ID.</summary>
    [FieldOffset(0x271)]
    [Source("698C90 builds the map ID of the centre from it; constructor sets 44")]
    public byte FixedAreaMapGridX;

    /// <summary>Third part (CC) of the map ID.</summary>
    [FieldOffset(0x272)]
    [Source("698C90 builds the map ID of the centre from it; constructor sets 39")]
    public byte FixedAreaMapGridZ;

    /// <summary>X of the centre, relative to the map tile.</summary>
    [FieldOffset(0x274)]
    [Source("698C90 converts it to the world position of the centre")]
    public float FixedAreaPosX;

    /// <summary>Z of the centre, relative to the map tile.</summary>
    [FieldOffset(0x278)]
    [Source("698C90 converts it to the world position of the centre")]
    public float FixedAreaPosZ;

    /// <summary>SpEffect of a player outside the fixed area.</summary>
    [FieldOffset(0x27C)]
    [Source("698C90 gives it to the main player while outside the area; constructor sets 9900020")]
    public int FixedAreaSpEffectId;

    /// <summary>Metres between two ground effects at the edge of the fixed area.</summary>
    [FieldOffset(0x280)]
    [Source("694580 divides the length of the edge by it")]
    public float FixedAreaGroundEffectSpacing;

    /// <summary>Metres between two edge effects at the edge of the fixed area.</summary>
    [FieldOffset(0x284)]
    [Source("692350 divides the length of the edge by it")]
    public float FixedAreaEdgeEffectSpacing;

    /// <summary>Scale of the ring of edge effects against the width of the fixed area.</summary>
    [FieldOffset(0x288)]
    [Source("692350 multiplies half the width by it")]
    public float FixedAreaEdgeWidthScale;

    /// <summary>Scale used with the depth of the fixed area when the edge effects are counted.</summary>
    [FieldOffset(0x28C)]
    [Source("692350 multiplies half the depth by it for the length of the edge")]
    public float FixedAreaEdgeDepthScale;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x290)]
    public byte Unk_290;

    /// <summary>First of up to 4 files the manager has asked for; the rest follow it.</summary>
    [FieldOffset(0x298)]
    [Source("68E060 waits until all are loaded, 68A0C0 gives them back to CSFile")]
    public nint FileRequests;

    /// <summary>Number of files in FileRequests.</summary>
    [FieldOffset(0x2B8)]
    [Source("element count of the vector at 298")]
    public ulong FileRequestCount;

    /// <summary>Model number of the map asset that is shown at the centre of the next circle, 0 for none.</summary>
    [FieldOffset(0x2C0)]
    [Source("697B70 picks it for the phase and the day; 6E7440 finds the asset by the model number and moves it to the centre")]
    public int CenterAssetModel;

    /// <summary>Instance number of the asset in CenterAssetModel.</summary>
    [FieldOffset(0x2C4)]
    [Source("6E7440 takes the asset whose model number fits and whose name ends in this number")]
    public int CenterAssetInstanceNo;

    /// <summary>Asset ID of the effect at the centre of the next circle, 0 for none. Only used on Day 1.</summary>
    [FieldOffset(0x2C8)]
    [Source("697B70 creates an asset with it at the centre on Day 1: 596920, or 394920 with GameMan.IsShiftingEarth4")]
    public int CenterEffectAssetId;

    /// <summary>Asset ID of the asset that is created once while a circle exists (596900 by default).</summary>
    [FieldOffset(0x2CC)]
    [Source("68DBC0 picks it from the map pattern flags 7601 to 7605; 696170 creates the asset")]
    public int CircleAssetId;

    /// <summary>Assets at the centre: 0 nothing to do, 1 hide the old ones, 2 wait and place the new ones, 3 remove all.</summary>
    [FieldOffset(0x2D4)]
    [Source("697B70 switches on it")]
    public byte CenterAssetState;

    /// <summary>Starts the change of the centre assets again once the running one is done.</summary>
    [FieldOffset(0x2D5)]
    [Source("697B70 sets it when a change comes while another one runs")]
    public bool CenterAssetUpdateRequest;

    /// <summary>Collision filter of that ray.</summary>
    [FieldOffset(0x2D8)]
    [Source("handed to the ray cast that looks for the ground below the centre in 697B70")]
    public uint CenterRayFilter;

    /// <summary>Fade time in seconds of the effect at the centre.</summary>
    [FieldOffset(0x2DC)]
    [Source("handed to the creation of the centre effect; twice the value is waited before it is removed")]
    public float CenterEffectFadeTime;

    /// <summary>Seconds until the old effect at the centre is removed.</summary>
    [FieldOffset(0x2E0)]
    [Source("697B70 counts it down and removes the old effect at 0")]
    public float CenterEffectRemoveTimer;

    /// <summary>Handle of that asset, -1 in both halves for none.</summary>
    [FieldOffset(0x2E8)]
    [Source("696170 stores the handle of the asset it creates with CircleAssetId")]
    public ulong CircleAssetHandle;

    /// <summary>Handle of that asset, -1 in both halves for none.</summary>
    [FieldOffset(0x2F0)]
    [Source("697B70 stores the handle of the asset it creates with CenterEffectAssetId")]
    public ulong CenterEffectHandle;

    /// <summary>Packed map ID CenterMarkerPosition is relative to, -1 for none.</summary>
    [FieldOffset(0x2F8)]
    [Source("697B70 stores the map of the circle; 68B8A0 hands it to the map and compass code")]
    public int CenterMarkerMapId;

    /// <summary>Centre of the circle whose assets are shown, relative to CenterMarkerMapId.</summary>
    [FieldOffset(0x2FC)]
    [Source("697B70 stores the centre of the circle; 68B8A0 hands it to the map and compass code")]
    public Vector3 CenterMarkerPosition;

    /// <summary>Height in metres added to the asset that shows the wall of the area.</summary>
    [FieldOffset(0x308)]
    [Source("693930 adds it to the height")]
    public float WallAssetHeightOffset;

    /// <summary>Map asset that shows the wall of the area, -1 while not looked up.</summary>
    [FieldOffset(0x30C)]
    [Source("inferred: scaled to the size of the area; 693930 stores the number of the asset it found by name and finds it by number after that")]
    public int WallAssetIndex;

    /// <summary>The wall asset fades in or is shown; otherwise it fades out.</summary>
    [FieldOffset(0x310)]
    [Source("693930 compares it with the wanted state and turns the fade around")]
    public bool IsWallAssetShown;

    /// <summary>Seconds since the wall asset began to fade in or out, 10 when done, negative when never shown.</summary>
    [FieldOffset(0x314)]
    [Source("693930 counts it up to 10; the opacity is a tenth of it")]
    public float WallAssetFadeTimer;

    /// <summary>Map asset high over the centre of the area whose look follows the shrinking, -1 while not looked up.</summary>
    [FieldOffset(0x318)]
    [Source("694050 finds the asset by name once and by this number after that")]
    public int OverheadAssetIndex;

    /// <summary>Height in metres of the asset in OverheadAssetIndex.</summary>
    [FieldOffset(0x31C)]
    [Source("694050 adds it to the height; constructor sets 300")]
    public float OverheadAssetHeight;

    /// <summary>Seconds since that asset began to fade in or out, 10 when done.</summary>
    [FieldOffset(0x320)]
    [Source("694050 counts it up to 10; the opacity is a tenth of it")]
    public float OverheadAssetFadeTimer;

    /// <summary>The asset in OverheadAssetIndex fades in or is shown.</summary>
    [FieldOffset(0x324)]
    [Source("694050 compares it with the wanted state and turns the fade around")]
    public bool IsOverheadAssetShown;

    /// <summary>Collision filter of the ray that finds the ground for the ground effects.</summary>
    [FieldOffset(0x328)]
    [Source("handed to the ray cast of 694580")]
    public uint GroundEffectRayFilter;

    /// <summary>Spacing of the ground effects at the edge of the circle in metres. The real distance between two points is twice this value.</summary>
    [FieldOffset(0x32C)]
    [Source("694580 divides radius * pi (half the circumference) by it to get the number of points")]
    public float GroundEffectSpacing;

    /// <summary>Distance in metres from the camera within which ground effects exist.</summary>
    [FieldOffset(0x330)]
    [Source("694580 keeps only points nearer to the camera than it")]
    public float GroundEffectDrawDistance;

    /// <summary>Height in metres added to a ground effect.</summary>
    [FieldOffset(0x334)]
    [Source("68E3D0 adds it to the height")]
    public float GroundEffectHeightOffset;

    /// <summary>Shortest time in seconds between two effects at one point.</summary>
    [FieldOffset(0x338)]
    [Source("694580 draws the wait of a point between this and the next field")]
    public float GroundEffectIntervalMin;

    /// <summary>Longest time in seconds between two effects at one point.</summary>
    [FieldOffset(0x33C)]
    [Source("694580 draws the wait of a point between the previous field and this")]
    public float GroundEffectIntervalMax;

    /// <summary>Number of ground effect points on the whole edge.</summary>
    [FieldOffset(0x340)]
    [Source("694580 divides the length of the edge by the spacing")]
    public int GroundEffectCount;

    /// <summary>Height in metres above the camera where the rays for the ground start.</summary>
    [FieldOffset(0x348)]
    [Source("692350 and 694580 add it to the camera height, only with GameMan.IsShiftingEarth4")]
    public float RayStartHeightOffset;

    /// <summary>Ground effects face the centre of the circle.</summary>
    [FieldOffset(0x34C)]
    [Source("68E3D0 turns the effect towards CircleCenter with it")]
    public bool TurnGroundEffectToCenter;

    /// <summary>Ground effects follow the slope of the ground.</summary>
    [FieldOffset(0x34D)]
    [Source("68E3D0 turns the effect to the normal of the ground with it")]
    public bool AlignGroundEffectToGround;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 6994C0.</summary>
    [FieldOffset(0x350)]
    public ulong Unk_350;

    /// <summary>Head of a tree map from the number of a ground effect point to its place and timer.</summary>
    [FieldOffset(0x358)]
    [Source("694580 adds the points near the camera and removes the others")]
    public nint GroundEffectMap;

    [FieldOffset(0x360)]
    [Source("element count of the tree at GroundEffectMap")]
    public ulong GroundEffectPointCount;

    /// <summary>Sound source at the edge of the area, near the player.</summary>
    [FieldOffset(0x368)]
    [Source("68B130 creates it with the name CircleBorderSe")]
    public MoWwiseSoundObj* BorderSoundObj;

    /// <summary>Sound that plays at the centre of the last circle, 0 for none.</summary>
    [FieldOffset(0x370)]
    [Source("6953B0 starts it in phase 2 and attaches it to CenterSoundLocation, 696170 stops it")]
    public nint CenterSound;

    /// <summary>World position of the border sound.</summary>
    [FieldOffset(0x380)]
    [Source("6953B0 stores the place it moves the sound source to")]
    public Vector4 BorderSoundPosition;

    /// <summary>Place of the sound at the centre.</summary>
    [FieldOffset(0x390)]
    [Source("6953B0 sets it to CircleCenter and attaches the sound of the last circle")]
    public CSFD4LocationMtx44Entity* CenterSoundLocation;

    /// <summary>Place of the border sound.</summary>
    [FieldOffset(0x398)]
    [Source("68B130 attaches it to BorderSoundObj; 6953B0 moves it")]
    public CSFD4LocationMtx44Entity* BorderSoundLocation;

    /// <summary>Border sound that plays: 0 none, 1 the normal one or that of the fixed area, 2 the one for a shrinking circle.</summary>
    [FieldOffset(0x3A0)]
    [Source("6953B0 stores which sound it started")]
    public byte BorderSoundState;

    /// <summary>Within this many metres of the centre the border sound of the circle is silent for a player who is inside.</summary>
    [FieldOffset(0x3A4)]
    [Source("6953B0 compares it with the distance from the player to the centre; constructor sets 12")]
    public float BorderSoundMinCenterDistance;

    /// <summary>Border sound is used for the fixed area too.</summary>
    [FieldOffset(0x3A8)]
    [Source("6953B0 and 68C3F0 test it for the fixed area")]
    public bool EnableFixedAreaBorderSound;

    /// <summary>Share of the size of the fixed area; within it the border sound is silent.</summary>
    [FieldOffset(0x3AC)]
    [Source("6953B0 multiplies the size of the fixed area by it for an inside test")]
    public float FixedAreaBorderSoundInnerScale;

    /// <summary>Metres the border sound of the fixed area keeps from the player, not used when negative.</summary>
    [FieldOffset(0x3B0)]
    [Source("6953B0 skips edge points nearer to the player than it, when above 0")]
    public float FixedAreaBorderSoundMinDistance;

    /// <summary>Every how many ground effect points one goes into BorderSoundPoints.</summary>
    [FieldOffset(0x3B4)]
    [Source("694580 adds every point whose number can be divided by it")]
    public int BorderSoundPointStep;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 27FC30.</summary>
    [FieldOffset(0x3B8)]
    public ulong Unk_3B8;

    /// <summary>Points on the edge of the fixed area, 16 bytes each.</summary>
    [FieldOffset(0x3C0)]
    [Source("694580 fills the vector, 6953B0 looks for the nearest point on it")]
    public nint BorderSoundPointsBegin;

    [FieldOffset(0x3C8)]
    [Source("end of the vector that starts at BorderSoundPointsBegin")]
    public nint BorderSoundPointsEnd;

    /// <summary>Not named yet. Seen: compared with CS::WorldPlayAreaManagerImp+3C8 BorderSoundPointsEnd; set to 0.</summary>
    [FieldOffset(0x3D0)]
    public ulong Unk_3D0;

    /// <summary>Metres from the player to the edge, 1500 without an area.</summary>
    [FieldOffset(0x3D8)]
    [Source("6953B0 stores the distance from the player to the nearest place on the edge; 68C3F0 gives it to the sound system")]
    public float BorderDistance;

    /// <summary>Collision filter of the ray that finds the ground for the edge effects.</summary>
    [FieldOffset(0x3DC)]
    [Source("handed to the ray cast of 692350")]
    public uint EdgeEffectRayFilter;

    /// <summary>Spacing of the edge effects at the edge of the circle in metres. The real distance between two points is twice this value.</summary>
    [FieldOffset(0x3E0)]
    [Source("692350 divides radius * pi (half the circumference) by it to get the number of points")]
    public float EdgeEffectSpacing;

    /// <summary>Shortest distance in metres from the camera at which edge effects exist.</summary>
    [FieldOffset(0x3E4)]
    [Source("692350 skips points nearer to the camera than it")]
    public float EdgeEffectMinDistance;

    /// <summary>Longest distance in metres from the camera at which edge effects exist.</summary>
    [FieldOffset(0x3E8)]
    [Source("692350 skips points further from the camera than it")]
    public float EdgeEffectMaxDistance;

    /// <summary>Height in metres added to an edge effect.</summary>
    [FieldOffset(0x3EC)]
    [Source("68F1D0 adds it to the height")]
    public float EdgeEffectHeightOffset;

    /// <summary>Metres the ring of edge effects is larger than the circle.</summary>
    [FieldOffset(0x3F0)]
    [Source("692350 adds it to CircleRadius")]
    public float EdgeEffectRadiusOffset;

    /// <summary>Not named yet. Seen: compared with CS::WorldPlayAreaManagerImp+3F8; set to CS::WorldPlayAreaManagerImp+3F8.</summary>
    [FieldOffset(0x3F4)]
    public float Unk_3F4;

    /// <summary>Not named yet. Seen: copied to CS::WorldPlayAreaManagerImp+3F4; compared with CS::WorldPlayAreaManagerImp+3F4.</summary>
    [FieldOffset(0x3F8)]
    public float Unk_3F8;

    /// <summary>Number of edge effect points on the whole edge.</summary>
    [FieldOffset(0x3FC)]
    [Source("692350 divides the length of the edge by the spacing")]
    public int EdgeEffectCount;

    /// <summary>Edge effects are turned to the area instead of keeping one direction.</summary>
    [FieldOffset(0x400)]
    [Source("68F1D0 turns the effect only with it")]
    public bool TurnEdgeEffectToCenter;

    /// <summary>Edge effects follow the height of the camera instead of the ground.</summary>
    [FieldOffset(0x401)]
    [Source("68F1D0 replaces the ground height with the camera height with it")]
    public bool EdgeEffectAtCameraHeight;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 688BC0.</summary>
    [FieldOffset(0x408)]
    public ulong Unk_408;

    /// <summary>Head of a tree map from the number of an edge effect point to its place and effect.</summary>
    [FieldOffset(0x410)]
    [Source("692350 adds the points between the two distances from the camera and removes the others")]
    public nint EdgeEffectMap;

    [FieldOffset(0x418)]
    [Source("element count of the tree at EdgeEffectMap")]
    public ulong EdgeEffectPointCount;

    /// <summary>SFX shown while the player is well outside the area, -1 for none; it differs per phase.</summary>
    [FieldOffset(0x424)]
    [Source("695F80 compares it with the wanted effect and replaces the effect when it differs")]
    public int OutsideSfxId;

    /// <summary>The player is outside by more than the margin of the SFX.</summary>
    [FieldOffset(0x430)]
    [Source("696170 and 698C90 compare the player's distance with the radius plus the margin; 695F80 shows the SFX with it")]
    public bool IsOutsideSfxNeeded;

    /// <summary>Metres outside the circle at which the outside SFX starts.</summary>
    [FieldOffset(0x434)]
    [Source("696170 adds it to CircleRadius")]
    public float OutsideSfxMargin;

    /// <summary>Added to the width of the fixed area for the same test.</summary>
    [FieldOffset(0x438)]
    [Source("698C90 adds it to the width of the fixed area")]
    public float FixedAreaOutsideSfxMargin;

    /// <summary>Moves, shows and hides the giant assets around the map (PlayAreaGiantAssetCtrlParam).</summary>
    [FieldOffset(0x440)]
    [Source("constructor makes it; 68E060 updates it")]
    public PlayAreaGiantAssetControl* GiantAssetControl;

    /// <summary>SpEffect that players outside the area get now, -1 for none.</summary>
    [FieldOffset(0x448)]
    [Source("696170 stores the SpEffect of the current circle, 698C90 that of the fixed area")]
    public int OutsideSpEffectId;

    /// <summary>Metres outside the circle at which the outside picture filter starts.</summary>
    [FieldOffset(0x44C)]
    [Source("696170 adds it to CircleRadius")]
    public float OutsideFilterMargin;

    /// <summary>Added to the width of the fixed area for the same test.</summary>
    [FieldOffset(0x450)]
    [Source("698C90 adds it to the width of the fixed area")]
    public float FixedAreaOutsideFilterMargin;

    /// <summary>Head of a tree map from player to whether they are inside.</summary>
    [FieldOffset(0x460)]
    [Source("696170 stores the inside result of every player in this tree, by the player's handle")]
    public nint PlayerInsideMap;

    [FieldOffset(0x468)]
    [Source("element count of the tree at PlayerInsideMap")]
    public ulong PlayerInsideCount;

    /// <summary>The main player is inside the area.</summary>
    [FieldOffset(0x470)]
    [Source("696170 and 698C90 set it from the distance to the centre")]
    public bool IsPlayerInside;

    /// <summary>The camera is inside the area.</summary>
    [FieldOffset(0x471)]
    [Source("696170 and 698C90 set it from the camera position")]
    public bool IsCameraInside;

    /// <summary>The picture filter for being outside is wanted.</summary>
    [FieldOffset(0x472)]
    [Source("696170 and 698C90 set it when the player is outside by more than the margin")]
    public bool IsOutsideFilterNeeded;

    /// <summary>The picture filter for being outside is on.</summary>
    [FieldOffset(0x473)]
    [Source("68E060 compares it with the wanted state and switches the filter over 3 seconds")]
    public bool IsOutsideFilterApplied;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1C8CE0.</summary>
    [FieldOffset(0x478)]
    public ulong Unk_478;

    /// <summary>Names of the asset textures that are replaced in this session, 48 bytes each.</summary>
    [FieldOffset(0x480)]
    [Source("filled from SessionRandomAssetTexReplaceParam by E847C0; 68BB10 compares texture names with it")]
    public nint TextureReplaceSourceBegin;

    [FieldOffset(0x488)]
    [Source("end of the vector that starts at TextureReplaceSourceBegin")]
    public nint TextureReplaceSourceEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1C8CE0.</summary>
    [FieldOffset(0x498)]
    public ulong Unk_498;

    /// <summary>Names of the textures used instead, in the same order.</summary>
    [FieldOffset(0x4A0)]
    [Source("filled from SessionRandomAssetTexReplaceParam by E847C0; 68BB10 returns the name found here")]
    public nint TextureReplaceTargetBegin;

    [FieldOffset(0x4A8)]
    [Source("end of the vector that starts at TextureReplaceTargetBegin")]
    public nint TextureReplaceTargetEnd;

    /// <summary>Not named yet. Seen: address passed as r9 to F8BE90; address passed as r9 to E847C0; set to 0.</summary>
    [FieldOffset(0x4B8)]
    public uint Unk_4B8;

    /// <summary>Number of texture replacements, 0 turns them off.</summary>
    [FieldOffset(0x4BC)]
    [Source("68DBC0 stores the number of names when both lists are equally long")]
    public int TextureReplaceCount;

    /// <summary>Weather the asset replacement was last worked out for.</summary>
    [FieldOffset(0x4C0)]
    [Source("68E060 copies WorldAreaWeather CurrentWeather")]
    public int CurrentWeather;

    /// <summary>Not named yet. Seen: passed as rdx to 687790; passed as rdx to 653630; set to 0.</summary>
    [FieldOffset(0x4C8)]
    public ulong Unk_4C8;

    /// <summary>Placement result of Day1Circle0.</summary>
    [FieldOffset(0x4F0)]
    [Source("6917C0 copies the placement result here")]
    public PlacedPlayAreaCircle PlacedDay1Circle0;

    /// <summary>Placement result of Day1Circle1.</summary>
    [FieldOffset(0x51C)]
    [Source("6917C0 copies the placement result here")]
    public PlacedPlayAreaCircle PlacedDay1Circle1;

    /// <summary>Placement result of Day1Circle2.</summary>
    [FieldOffset(0x548)]
    [Source("6917C0 copies the placement result here")]
    public PlacedPlayAreaCircle PlacedDay1Circle2;

    /// <summary>Placement result of Day2Circle0.</summary>
    [FieldOffset(0x574)]
    [Source("6917C0 copies the placement result here")]
    public PlacedPlayAreaCircle PlacedDay2Circle0;

    /// <summary>Placement result of Day2Circle1.</summary>
    [FieldOffset(0x5A0)]
    [Source("6917C0 copies the placement result here")]
    public PlacedPlayAreaCircle PlacedDay2Circle1;

    /// <summary>Placement result of Day2Circle2.</summary>
    [FieldOffset(0x5CC)]
    [Source("6917C0 copies the placement result here")]
    public PlacedPlayAreaCircle PlacedDay2Circle2;

    /// <summary>Height of the centre effect in the world.</summary>
    [FieldOffset(0x634)]
    [Source("697B70 uses it instead of the ground height when above 0; constructor sets -1")]
    public float CenterEffectHeightOverride;

    /// <summary>Turns the circle off at the next update.</summary>
    [FieldOffset(0x646)]
    [Source("696170 drops the circles in use and the pending ones with it, then clears it")]
    public bool ClearRequest;

    /// <summary>Turns off the SFX for being outside.</summary>
    [FieldOffset(0x647)]
    [Source("695F80 shows no outside SFX with it")]
    public bool DisableOutsideSfx;

    /// <summary>Turns off the edge effects.</summary>
    [FieldOffset(0x648)]
    [Source("692350 removes the edge effects with it")]
    public bool DisableEdgeEffects;

    /// <summary>Turns off the ground effects.</summary>
    [FieldOffset(0x649)]
    [Source("694580 removes the ground effects with it")]
    public bool DisableGroundEffects;
}
