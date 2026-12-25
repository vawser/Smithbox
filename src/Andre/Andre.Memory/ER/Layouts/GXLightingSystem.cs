using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem+D410 points to at 0x8. It has no vtable, so the game doesn't tell its name. Adds up the light of every light source.</summary>
[GameClass("GXSR::GXRenderingSystem+D410+8", Size = 0x380)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x380)]
public unsafe struct GXLightingSystem
{
    [FieldOffset(0x0)]
    public byte Unk_0;

    /// <summary>Not named yet. Seen: compared with 1; compared with 4; compared with 3.</summary>
    [FieldOffset(0x1)]
    public byte Unk_1;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to virtual 10 of GXSR::GXRenderingSystem+D410; tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: address passed as rcx to 1AD7630; address passed as rcx to 1AD7770; address passed as rcx to 1AD76A0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: address passed as r9 to 1B264A0; address passed as r9 to 24FEAE0; set to 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: address passed as r9 to 1B26B60; set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); tested for 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); tested for 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); tested for 0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); tested for 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: address passed as rdx to 19F24D0; passed as rcx to 1AF1CA0; copied to another object.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 1AD0810.</summary>
    [FieldOffset(0x130)]
    public GXLightingSystem_130* Unk_130;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 1AD07C0.</summary>
    [FieldOffset(0x138)]
    public GXLightingSystem_138* Unk_138;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 1AD0810.</summary>
    [FieldOffset(0x140)]
    public GXLightingSystem_140* Unk_140;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 1AD0810.</summary>
    [FieldOffset(0x148)]
    public GXLightingSystem_148* Unk_148;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1AD07C0; tested for 0.</summary>
    [FieldOffset(0x150)]
    public nint Unk_150;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 1AD07C0.</summary>
    [FieldOffset(0x1B0)]
    public GXLightingSystem_1B0* Unk_1B0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x218)]
    public ulong Unk_218;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 0; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x228)]
    public ulong Unk_228;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x230)]
    public ulong Unk_230;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); tested for 0.</summary>
    [FieldOffset(0x240)]
    public ulong Unk_240;

    /// <summary>Not named yet. Seen: address passed as rcx to 1AD7630; address passed as rcx to 1AD7770; address passed as rcx to 1AD76A0.</summary>
    [FieldOffset(0x248)]
    public ulong Unk_248;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXStructuredBufferBase+0 (on GXBS::TGXStructuredBuffer&lt;GXSR::GXLightingSystem::FramebufferFlatElement&gt;); points to an object: reads its +10 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x250)]
    public ulong Unk_250;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXStructuredBufferBase+0 (on GXBS::TGXStructuredBuffer&lt;GXSR::GXLightingSystem::FramebufferFlatElement&gt;); points to an object: reads its +10 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x258)]
    public ulong Unk_258;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXStructuredBufferBase+0 (on GXBS::TGXStructuredBuffer&lt;GXSR::GXLightingSystem::LIGHT_INDICES_ST&gt;); points to an object: reads its +0 (UInt64); passed as rcx to 1B28070.</summary>
    [FieldOffset(0x260)]
    public ulong Unk_260;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXStructuredBufferBase+0 (on GXBS::TGXStructuredBuffer&lt;GXSR::GXLightingSystem::POINTLIGHT_SHADOW_ST&gt;); points to an object: reads its +0 (UInt64); passed as rcx to 1A98A60.</summary>
    [FieldOffset(0x268)]
    public ulong Unk_268;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXStructuredBufferBase+0 (on GXBS::TGXStructuredBuffer&lt;GXSR::GXLightingSystem::SPOTLIGHT_SHADOW_ST&gt;); points to an object: reads its +0 (UInt64); passed as rcx to 1A98A60.</summary>
    [FieldOffset(0x270)]
    public ulong Unk_270;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXStructuredBufferBase+0 (on GXBS::TGXStructuredBuffer&lt;GXSR::GXLightingSystem::DEBUG_INFO&gt;); points to an object: reads its +0 (UInt64); passed as rcx to 1A98A60.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXStructuredBufferBase+0 (on GXBS::TGXStructuredBuffer&lt;GXSR::GXLightingSystem::WORK_DATA&gt;); points to an object: reads its +0 (UInt64); passed as rcx to 1A98A60.</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXStructuredBufferBase+0 (on GXBS::TGXStructuredBuffer&lt;GXSR::GXLightingSystem::LOOKUP_ST&gt;); points to an object: reads its +0 (UInt64); passed as rcx to 1A98A60.</summary>
    [FieldOffset(0x288)]
    public ulong Unk_288;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x2F0)]
    public ulong Unk_2F0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x300)]
    public ulong Unk_300;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x308)]
    public ulong Unk_308;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); tested for 0.</summary>
    [FieldOffset(0x310)]
    public ulong Unk_310;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x318)]
    public ulong Unk_318;

    /// <summary>The graphics card can run the light shaders that use wave operations.</summary>
    [FieldOffset(0x320)]
    [Source("1B29020 asks the D3D12 device for its options (feature 8) and sets it when wave operations work with 32 to 64 lanes; 1B29FE0 then picks another shader")]
    public bool SupportsWaveOps;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 1AD07C0.</summary>
    [FieldOffset(0x328)]
    public GXLightingSystem_328* Unk_328;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x338)]
    public ulong Unk_338;

    /// <summary>Not named yet. Seen: set to the result of 1B2FCE0; compared with GXLightingSystem&lt;GXSR::GXRenderingSystem+D410+8&gt;+348; is an index into a table.</summary>
    [FieldOffset(0x340)]
    public ulong Unk_340;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (add the result of 1B2FCE0); compared with GXLightingSystem&lt;GXSR::GXRenderingSystem+D410+8&gt;+340; compared with a calculation with GXLightingSystem&lt;GXSR::GXRenderingSystem+D410+8&gt;+340.</summary>
    [FieldOffset(0x348)]
    public ulong Unk_348;

    [FieldOffset(0x358)]
    public float Unk_358;

    [FieldOffset(0x35C)]
    public float Unk_35C;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x360)]
    public byte Unk_360;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x361)]
    public byte Unk_361;

    [FieldOffset(0x364)]
    public int Unk_364;

    [FieldOffset(0x368)]
    public int Unk_368;

    /// <summary>Not named yet. Seen: compared with 10h; shr 4.</summary>
    [FieldOffset(0x36C)]
    public uint Unk_36C;

    /// <summary>Not named yet. Seen: compared with 10h; compared with 8.</summary>
    [FieldOffset(0x370)]
    public uint Unk_370;

    [FieldOffset(0x374)]
    public uint Unk_374;
}
