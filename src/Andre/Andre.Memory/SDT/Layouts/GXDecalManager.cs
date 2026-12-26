using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXDecalManager. Draws the decals (blood, dirt, burn marks) and paints them on models.</summary>
[GameClass("GXSR::GXDecalManager", Vtable = 0x32413E8, Size = 0x4F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4F0)]
public unsafe struct GXDecalManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("1FC870 stores the new world here, which owns the manager")]
    public GXWorld* World;

    /// <summary>Not named yet. Seen: passed as r8 to 355640 sets up or destroys GXSR::GXDecalTraverser; set to 1.</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    [Source("constructor 18F220 stores its argument; 18F770 makes the slot tables with it, 190690 the decals")]
    public nint Allocator;

    [FieldOffset(0x28)]
    [Source("190F00 passes it as the head of the vector at +30")]
    public nint PaintRequestsAllocator;

    /// <summary>Decals that wait to be painted on a model.</summary>
    [FieldOffset(0x30)]
    [Source("entries of 30h bytes, each a receiver and what to paint; 190F00 adds one, 1910F0 paints them, up to MaxPaintsPerFrame each time")]
    public nint PaintRequestsBegin;

    [FieldOffset(0x38)]
    [Source("end of the vector at +30 (1910F0)")]
    public nint PaintRequestsEnd;

    [FieldOffset(0x40)]
    [Source("third pointer of the vector at +30, cleared by 18F650")]
    public nint PaintRequestsCapacityEnd;

    [FieldOffset(0x48)]
    [Source("190C60 passes it as the head of the vector at +50")]
    public nint ReceiversAllocator;

    /// <summary>Models that decals can be painted on (GXDecalReceiver).</summary>
    [FieldOffset(0x50)]
    [Source("190C60 makes a GXDecalReceiver for a model and adds it; 190DD0 takes it out")]
    public nint ReceiversBegin;

    [FieldOffset(0x58)]
    [Source("end of the vector at +50 (190C60)")]
    public nint ReceiversEnd;

    [FieldOffset(0x60)]
    [Source("190C60 grows the list when the end reaches it")]
    public nint ReceiversCapacityEnd;

    /// <summary>Write 1 to remove every decal once.</summary>
    [FieldOffset(0x68)]
    [Source("set by the button \"Destroy All Decals\" (193AE0); 1910F0 wipes every receiver, removes all decals (190300) and clears it again")]
    public bool DestroyAllRequested;

    [FieldOffset(0x70)]
    [Source("190690 passes it as the head of the vector at +78")]
    public nint DecalsAllocator;

    /// <summary>Decals in the world (GXDecalBase).</summary>
    [FieldOffset(0x78)]
    [Source("190690 adds a new GXDeferredDecal or GXPaintDecal; 1903D0 updates each and takes out finished ones")]
    public nint DecalsBegin;

    [FieldOffset(0x80)]
    [Source("end of the vector at +78 (190690)")]
    public nint DecalsEnd;

    [FieldOffset(0x88)]
    [Source("190690 grows the list when the end reaches it")]
    public nint DecalsCapacityEnd;

    /// <summary>
    /// Draws the decals on the surfaces of the world.<br/>
    /// Points to a GXSR::GXDeferredDecalRenderer<br/>
    /// </summary>
    [FieldOffset(0x90)]
    [Source("18F770 takes it from its settings or makes one")]
    public nint DecalRenderer;

    /// <summary>Takes painted decals off a model that has two paint textures.</summary>
    [FieldOffset(0x98)]
    [Source("18FCA0 loads Decal_Erase2RT")]
    public nint EraseShader2;

    /// <summary>Takes painted decals off a model that has three paint textures.</summary>
    [FieldOffset(0xA0)]
    [Source("18FCA0 loads Decal_Erase3RT")]
    public nint EraseShader3;

    [FieldOffset(0xA8)]
    [Source("18FCA0 loads two sets of 21; the decal renderer (352E02) picks one by the kind of the decal")]
    public fixed ulong PixelShaders[42];

    [FieldOffset(0x1F8)]
    [Source("18FCA0 loads two sets of 6; the decal renderer (352E16) picks one")]
    public fixed ulong VertexShaders[12];

    /// <summary>Vertex layouts of VertexShaders.</summary>
    [FieldOffset(0x258)]
    [Source("18FCA0 makes one from each vertex shader; the decal renderer (3547A0) sets the one with the same number")]
    public fixed ulong InputLayouts[12];

    [FieldOffset(0x2B8)]
    [Source("18F770 makes it with entries of 1A0h bytes; the decal renderer (354302) fills it")]
    public nint DecalConstantBuffer;

    [FieldOffset(0x2C8)]
    [Source("18F770 makes it with entries of 50h bytes; the decal renderer (353DCE) fills it")]
    public nint SmallConstantBuffer;

    /// <summary>Corners of the box a decal is drawn in.</summary>
    [FieldOffset(0x2D8)]
    [Source("18F770 makes it with 60h bytes, 8 points; 1915C0 binds it with a stride of 0Ch")]
    public nint CubeVertexBuffer;

    /// <summary>Index buffer of the box a decal is drawn in.</summary>
    [FieldOffset(0x2E0)]
    [Source("18F770 makes it with 1Ch bytes, 14 indices; 1915C0 binds it")]
    public nint CubeIndexBuffer;

    [FieldOffset(0x2E8)]
    [Source("18F770 makes 4 sets of 2 by 2")]
    public fixed ulong DepthStencilStates[16];

    [FieldOffset(0x368)]
    [Source("18F770 makes it; the decal renderer (354639) sets it")]
    public nint BlendState;

    /// <summary>Meant to turn decals on surfaces off during cutscenes, but nothing in this game checks it.</summary>
    [FieldOffset(0x378)]
    [Source("editor 191B20, label \"Enable Draw(Deferred) for Program\"; starts at 1; EC80E0 sets it to 0 before a cutscene and EC7A20 back to 1 after it; a search for the offset finds no reader")]
    public bool DrawsDecals;

    /// <summary>Decals on the surfaces of the world are drawn.</summary>
    [FieldOffset(0x379)]
    [Source("editor 191B20; label \"Enable Draw(Deferred)\"; starts 1; 190540 skips the drawing while it is 0")]
    public bool DrawsDecalsDebug;

    /// <summary>Table from slot to decal; 0 = free slot.</summary>
    [FieldOffset(0x388)]
    [Source("18F770 makes DecalSlotCapacity entries; 1917B0 looks a decal up by the lower half of its handle")]
    public nint DecalSlots;

    /// <summary>Serial number per slot, so an old handle can't match a reused slot.</summary>
    [FieldOffset(0x390)]
    [Source("191720 raises the 16-bit number of a slot each time it is given out; 1917B0 compares it with the upper half of a handle")]
    public nint SlotSerials;

    /// <summary>Number of slots for decals. When all are used, a new decal replaces the oldest.</summary>
    [FieldOffset(0x398)]
    [Source("18F770 takes it from its settings, or 512; 190690 removes the oldest decal when no slot is free")]
    public uint DecalSlotCapacity;

    /// <summary>Slot that was last given out.</summary>
    [FieldOffset(0x39C)]
    [Source("191720 starts its search for a free slot after it")]
    public uint LastSlot;

    /// <summary>Most decals painted on models in one frame; -1 has no limit.</summary>
    [FieldOffset(0x3A0)]
    [Source("editor 191B20; label \"Max PaintCount per frame\"; 1910F0 stops painting at it; starts -1")]
    public int MaxPaintsPerFrame;

    /// <summary>Distance in metres from the near side of the decal's box at which the decal starts to fade in.</summary>
    [FieldOffset(0x3A4)]
    [Source("editor 191B20; label \"NearFade Start[m]\"; 352A30 divides it by the depth of the decal's own box (3541B3)")]
    public float NearFadeStart;

    /// <summary>Metres over which a decal fades in at the near side of its box; 0 for no fade.</summary>
    [FieldOffset(0x3A8)]
    [Source("editor 191B20; label \"NearFade Range[m]\"; starts 0.25; 352A30 divides it by the depth of the decal's own box")]
    public float NearFadeRange;

    /// <summary>Distance in metres from the near side of the decal's box at which the decal starts to fade out. Below 0 the fade ends at the far side of the box.</summary>
    [FieldOffset(0x3AC)]
    [Source("editor 191B20; label \"FarFade  Start[m]\"; starts -1; 352A30 takes the depth of the decal's own box less FarFadeRange when it is below 0 or beyond the box")]
    public float FarFadeStart;

    /// <summary>Metres over which a decal fades out towards the far side of its box; 0 for no fade.</summary>
    [FieldOffset(0x3B0)]
    [Source("editor 191B20; label \"FarFade  Range[m]\"; starts 0.5; 352A30 divides it by the depth of the decal's own box")]
    public float FarFadeRange;

    /// <summary>Largest angle in radians between a surface and a decal at which the decal is drawn.</summary>
    [FieldOffset(0x3B4)]
    [Source("editor 191B20, label \"NormalThreshold [Deg]\", shown in degrees; 18F220 starts it at pi; the renderer (354253) gives the shader its cosine")]
    public float NormalThreshold;

    /// <summary>Angle in radians over which a decal fades past NormalThreshold.</summary>
    [FieldOffset(0x3B8)]
    [Source("editor 191B20, label \"NormalThreshold FadeRange[Deg]\", shown in degrees; the renderer (35425F) adds it to NormalThreshold and gives the shader the cosine of the sum")]
    public float NormalFadeRange;

    [FieldOffset(0x3C0)]
    [Source("190690 takes it around changes of the decal list")]
    public DLPlainSpinLock DecalsLock;

    [FieldOffset(0x3D0)]
    [Source("190F00 takes it around changes of the paint requests")]
    public DLPlainSpinLock PaintRequestsLock;

    [FieldOffset(0x3E0)]
    [Source("190C60 takes it around changes of the receiver list")]
    public DLPlainSpinLock ReceiversLock;

    /// <summary>Debug menu of the decals.</summary>
    [FieldOffset(0x3F0)]
    [Source("191960 makes a dialog titled \"DecalManager\" and stores it here")]
    public GUITweakerDialog* DebugDialog;

    /// <summary>Finds the textures of a test decal. Empty in this game, so a test decal is made only with DebugHeightWet, which needs no texture (191890).</summary>
    [FieldOffset(0x400)]
    [Source("the button \"Generate Decal\" (1931A0) asks it for the textures blood%09d_a and dp%09d_a by name; a search for the offset finds no code that sets it after the constructor's 0")]
    public nint DebugTextureRepository;

    /// <summary>Place and direction in the world for a new test decal. Always the origin unless something writes it.</summary>
    [FieldOffset(0x410)]
    [Source("only the constructor writes it, as the identity; 1931A0 takes the fourth row as the place, the third row with a minus sign as the direction and the first row as the side")]
    public Matrix4x4 DebugTransform;

    /// <summary>The test decal is made without a normal map.</summary>
    [FieldOffset(0x450)]
    [Source("editor 191B20, label \"No Normal Map\"; starts at 1; 1931A0 loads the texture ending in _n only while it is 0")]
    public bool DebugWithoutNormalMap;

    /// <summary>The test decal is made without its specular textures.</summary>
    [FieldOffset(0x451)]
    [Source("editor 191B20, label \"No Specular Map\"; 1931A0 then leaves out the specular textures, whose names end in _r, _p and _s")]
    public bool DebugWithoutSpecularMap;

    [FieldOffset(0x452)]
    [Source("editor 191B20; label \"Use Blood Texture\"; 1931A0 then takes the textures named blood instead of dp")]
    public bool DebugBloodTexture;

    /// <summary>The test decal uses a glow texture.</summary>
    [FieldOffset(0x453)]
    [Source("editor 191B20, label \"Use Emissive Map\"; 1931A0 then loads the texture ending in _e")]
    public bool DebugEmissiveMap;

    /// <summary>The test decal uses a mask texture.</summary>
    [FieldOffset(0x454)]
    [Source("editor 191B20, label \"Use Mask Map\"; starts at 1; 1931A0 then loads the texture ending in _m")]
    public bool DebugMaskMap;

    /// <summary>The test decal uses a metallic texture.</summary>
    [FieldOffset(0x455)]
    [Source("editor 191B20, label \"Use MetallicTex\"; 1931A0 then loads the texture ending in _r as the metallic texture in place of the specular one")]
    public bool DebugMetallicMap;

    /// <summary>New decals on the surfaces of the world are allowed. Only the debug editor uses it.</summary>
    [FieldOffset(0x456)]
    [Source("editor 191B20; label \"Enable Spawn(Deferred)\"; starts 1")]
    public bool CanSpawnDecals;

    /// <summary>New decals painted on models are allowed. Only the debug editor uses it.</summary>
    [FieldOffset(0x457)]
    [Source("editor 191B20; label \"Enable Spawn(Paint)\"; starts 1")]
    public bool CanSpawnPaint;

    /// <summary>Only shown in the debug editor; nothing counts it up.</summary>
    [FieldOffset(0x45C)]
    [Source("editor 191B20; label \"Generated Decal Count\"")]
    public int DebugGeneratedCount;

    /// <summary>Paint layer of the test decal and of the test buttons, 0 to 7.</summary>
    [FieldOffset(0x460)]
    [Source("editor 191B20, label \"LayerNo\", 0 to 7; 1931A0 puts it in the new decal; 1910F0 erases this layer, and clears the layers in the mask 1 shifted left by it")]
    public int DebugLayer;

    /// <summary>Only shown in the debug editor; nothing uses it.</summary>
    [FieldOffset(0x464)]
    [Source("editor 191B20, label \"Specular Blend Scale\", 0 to 1; 1931A0 puts a fixed 1 in the decal in its place; a search for the offset finds no reader")]
    public float DebugSpecularBlendScale;

    /// <summary>Factor on the test decal's colour, for red, green and blue.</summary>
    [FieldOffset(0x468)]
    [Source("editor 191B20, label \"Diffuse Scale\", 0 to 4; 1931A0 puts it in the new decal; 362C6B multiplies the colour by it")]
    public Vector3 DebugDiffuseScale;

    /// <summary>Factor on the test decal's specular colour, for red, green and blue.</summary>
    [FieldOffset(0x474)]
    [Source("editor 191B20, label \"Reflectance Scale\", 0 to 4; 1931A0 puts it in the new decal; 36323E uses only the first number of it for a paint decal with a specular texture")]
    public Vector3 DebugReflectanceScale;

    /// <summary>Factor on the metallic value of the test decal.</summary>
    [FieldOffset(0x480)]
    [Source("editor 191B20, label \"Metallic Scale\", 0 to 4; starts at 1; 1931A0 puts it in the new decal; 363245 hands it to the shader of a paint decal without a specular texture")]
    public float DebugMetallicScale;

    /// <summary>Factor on the shininess of the test decal.</summary>
    [FieldOffset(0x484)]
    [Source("editor 191B20, label \"Shininess Scale\", 0 to 1; starts at 1; 1931A0 puts it in the new decal; 363252 hands it to the shader")]
    public float DebugShininessScale;

    /// <summary>Strength of the test decal's glow.</summary>
    [FieldOffset(0x488)]
    [Source("editor 191B20, label \"Emissive Intensity\", 0 to 10; starts at 5; 1931A0 puts it in the new decal; 36325F hands it to the shader")]
    public float DebugEmissiveIntensity;

    /// <summary>How the test decal is mixed with the surface: 1 lies over it, 2 multiplies with it.</summary>
    [FieldOffset(0x48C)]
    [Source("editor 191B20, label \"Blend Mode\", with 1 \"Transparent\" and 2 \"Modulate\"; starts at 1; 1931A0 puts it in the new decal")]
    public int DebugBlendMode;

    /// <summary>Width and height of the test decal in metres.</summary>
    [FieldOffset(0x490)]
    [Source("editor 191B20, label \"Length\"; starts at 2; 1931A0 stores it as width and as height; 191890 makes no decal for 0")]
    public float DebugLength;

    /// <summary>Depth of the test decal's box in metres.</summary>
    [FieldOffset(0x494)]
    [Source("editor 191B20, label \"Depth\", 0.1 to 10; starts at 5; 1931A0 stores it as the depth of the box; 191890 makes no decal for 0")]
    public float DebugDepth;

    /// <summary>Number in the names of the test decal's textures.</summary>
    [FieldOffset(0x498)]
    [Source("editor 191B20, label \"Texture ID\", 0 to 9999; 1931A0 puts it in the texture names")]
    public int DebugTextureId;

    /// <summary>Kind of the test decal: 0 on the world, 1 painted on models.</summary>
    [FieldOffset(0x49C)]
    [Source("editor 191B20; label \"Type\"; 1931A0 puts it in the new decal and 190690 makes a GXDeferredDecal for 0, a GXPaintDecal for 1")]
    public int DebugType;

    /// <summary>How much wider the test decal's box is at its far end; 1 for a straight box.</summary>
    [FieldOffset(0x4A0)]
    [Source("editor 191B20; label \"Far Plane Scale\"; 191890 makes no decal when it is below 1; 352A30 widens the box by it")]
    public float DebugFarPlaneScale;

    /// <summary>Only shown in the debug editor; nothing uses it.</summary>
    [FieldOffset(0x4B0)]
    [Source("editor 191B20, label \"Cube Center Offset\"; a search for the offset finds only the constructor and the editor")]
    public Vector3 DebugCenterOffset;

    /// <summary>How much of the paint the test erase takes off; 1 for all of it.</summary>
    [FieldOffset(0x4C0)]
    [Source("editor 191B20, label \"[Erase] EraseAlpha\", 0 to 1; 1910F0 passes it on; 361D1E and 1A2B42 hand 1 less this to the shader")]
    public float DebugEraseAlpha;

    /// <summary>Bits for the paint textures the test erase works on: 1 colour, 2 specular, 4 glow.</summary>
    [FieldOffset(0x4C4)]
    [Source("editor 191B20, label \"[Erase] EraseTargetFlag\", 0 to 1Fh; starts at 1Fh; 361EF6 and 1A297B take its low 5 bits as the number of a blend state; 1A2BFF picks EraseShader3 with bit 4")]
    public uint DebugEraseTargets;

    /// <summary>Length over which the test erase fades at DebugEraseHeight; 0 for a sharp edge. Used only with DebugErasesByModel.</summary>
    [FieldOffset(0x4C8)]
    [Source("editor 191B20, label \"[Erase] FadeLength\", 0 to 1000; 1910F0 passes it on; 361B10 hands 1 divided by it to the shader")]
    public float DebugEraseFadeLength;

    /// <summary>Height at which the test erase ends. Used only with DebugErasesByModel. The program code does not show what it is measured from.</summary>
    [FieldOffset(0x4CC)]
    [Source("editor 191B20, label \"[Erase] EraseHeight\", -1000 to 1000; 1910F0 passes it on; 361B10 hands it to the shader unchanged")]
    public float DebugEraseHeight;

    /// <summary>The test erase works on the other side of DebugEraseHeight.</summary>
    [FieldOffset(0x4D0)]
    [Source("editor 191B20, label \"[Erase] HeightReverse\"; 1910F0 passes it on; 361CEE then gives the shader the fade with a minus sign")]
    public bool DebugEraseHeightReversed;

    [FieldOffset(0x4D1)]
    [Source("the button \"Erase(TexBase)\" (193AF0) sets it; 1910F0 erases on every receiver and clears it")]
    public bool DebugEraseRequested;

    [FieldOffset(0x4D2)]
    [Source("the button \"Clear\" (193B00) sets it; 1910F0 clears the layer on every receiver and clears it")]
    public bool DebugClearRequested;

    /// <summary>Only shown in the debug editor; nothing checks it.</summary>
    [FieldOffset(0x4D3)]
    [Source("editor 191B20; label \"Repeat Paint\"")]
    public bool DebugRepeatsPaint;

    /// <summary>Decals are drawn without testing the depth range of their box.</summary>
    [FieldOffset(0x4D4)]
    [Source("editor 191B20, label \"Disable Depth Bounds\"; 191560 and the renderer (35468F) take states with the depth range test only while it is 0")]
    public bool DepthBoundsDisabled;

    /// <summary>The depth range of a decal is worked out from the corners of its box; 0 uses a simpler calculation.</summary>
    [FieldOffset(0x4D5)]
    [Source("editor 191B20, label \"Calc Detail Depth Bounds\"; starts at 1; 353597 then takes the depth range from the 8 corners of the box, else it goes to 3536EC")]
    public bool CalculatesDepthBounds;

    [FieldOffset(0x4D6)]
    [Source("editor 191B20; label \"Enable PrePass\"; the renderer checks it (35455E)")]
    public bool PrePassEnabled;

    /// <summary>The test decal makes the surface wet.</summary>
    [FieldOffset(0x4D7)]
    [Source("editor 191B20, label \"Write Wet\"; 1931A0 puts it in the new decal; 3617A5 leaves out a drawing step with it and 3619BC picks another way of drawing")]
    public bool DebugWritesWet;

    /// <summary>The wetness of the test decal is limited by DebugWetHeight. Used only with DebugWritesWet.</summary>
    [FieldOffset(0x4D8)]
    [Source("editor 191B20, label \"- Height Wet\"; 1931A0 puts it in the new decal; 3619C2 picks another way of drawing when DebugWritesWet is set too")]
    public bool DebugHeightWet;

    /// <summary>Wet on the other side of DebugWetHeight.</summary>
    [FieldOffset(0x4D9)]
    [Source("editor 191B20, label \"-- Reverse\"; 1931A0 puts it in the new decal; 363343 then gives the shader the fade with a minus sign")]
    public bool DebugHeightWetReversed;

    /// <summary>Height at which the wetness of a test decal ends. The program code does not show what it is measured from.</summary>
    [FieldOffset(0x4DC)]
    [Source("editor 191B20, label \"Height\", -1000 to 1000; starts at 1; 1931A0 puts it in the new decal; 363316 hands it to the shader unchanged")]
    public float DebugWetHeight;

    /// <summary>Length over which the wetness of a test decal fades at DebugWetHeight; 0 for a sharp edge.</summary>
    [FieldOffset(0x4E0)]
    [Source("editor 191B20, label \"Fade Length\", 0 to 1000; 1931A0 puts it in the new decal; 363330 hands 1 divided by it to the shader")]
    public float DebugWetFadeLength;

    /// <summary>The test erase goes by the height on the model instead of taking paint off the whole texture.</summary>
    [FieldOffset(0x4E4)]
    [Source("the button \"Erase(TexBase)\" sets it to 0 (193AF0), \"Erase(ModelBase)\" to 1; 1910F0 passes it on as the kind of the erasing; 1A25E0 runs 361B10 for the model and 1A27F0 for the whole texture")]
    public bool DebugErasesByModel;

    /// <summary>The last test decal, which DebugMaterialValue is written to.</summary>
    [FieldOffset(0x4E8)]
    [Source("1931A0 stores the handle the creation returns; 1903D0 looks it up in the decal slots, but not for 0 or FFFFFFFF")]
    public uint DebugDecalHandle;

    /// <summary>Value written to the material of the last test decal.</summary>
    [FieldOffset(0x4EC)]
    [Source("editor 191B20, group \"Material Param Debug\", 0 to 10; 1903D0 hands it each frame to the material overrides (30A770) of the decal in DebugDecalHandle")]
    public float DebugMaterialValue;
}
