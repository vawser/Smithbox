using StudioCore.Application;
using System;
using System.Numerics;
using Veldrid;
using Vortice.Vulkan;

namespace StudioCore.Renderer;

/// <summary>
///     The light cluster grid of one pipeline: the view split into <see cref="ClustersX" /> x <see cref="ClustersY" />
///     tiles in <see cref="ClustersZ" /> depth slices, each listing the map's lights (<see cref="SceneLightTable" />)
///     and irradiance volumes (<see cref="IrradianceVolumeTable" />) that may reach it. The flver shader then loops over
///     its pixel's cluster instead of over the whole tables, which it did for every pixel. Each list is a superset of
///     what lights the cluster's pixels and keeps table order, and the shader still makes its own range and bounds
///     tests, so the image is the same; a cluster with more than it holds, a point outside the view and an
///     orthographic view all fall back to the whole tables.
///     <para>
///         Built each frame by Shaders/LightClusters.comp, as the camera and the tables change, into one allocation of
///         the material buffer, which the flver shader already binds (set 4). The layout is in Shaders/LightClusters.glsl,
///         whose constants match those here.
///     </para>
/// </summary>
public sealed class LightClusterPass : IDisposable
{
    public const uint ClustersX = 16;
    public const uint ClustersY = 9;
    public const uint ClustersZ = 24;
    public const uint ClusterCount = ClustersX * ClustersY * ClustersZ;

    public const uint MaxLights = 128;
    public const uint MaxVolumes = 32;

    /// <summary>16 byte rows per cluster: the header, then the lights' and the volumes' indices, eight to a row</summary>
    public const uint Stride = 1 + MaxLights / 8 + MaxVolumes / 8;

    private const uint RowSize = 16;

    /// <summary>The view depth the first slice ends near (it also takes everything nearer)</summary>
    private const float NearDepth = 1.0f;

    /// <summary>The view depth the last slice starts at; it takes everything farther, up to <see cref="LastSliceDepth" /></summary>
    private const float FarDepth = 4000.0f;

    private const float LastSliceDepth = 100000.0f;

    private static ResourceLayout Layout;
    private static ComputePass Compute;

    private readonly SceneRenderPipeline _pipeline;

    private GPUBufferAllocator.GPUBufferHandle _allocation;
    private ResourceSet _set;
    private DeviceBuffer _boundBuffer;
    private bool _disposed;

    public LightClusterPass(SceneRenderPipeline pipeline)
    {
        _pipeline = pipeline;
    }

    /// <summary>Whether the scene params last uploaded read the grid, so it must be built before the scene's draws</summary>
    public bool Built { get; private set; }

    /// <summary>
    ///     For a frame whose viewport draws nothing (hidden): no dispatch, until <see cref="Prepare" /> wants the grid again
    /// </summary>
    public void Skip()
    {
        Built = false;
    }

    /// <summary>
    ///     Sets the grid's scene params for this frame, on the upload, once the tables' counts in
    ///     <paramref name="sceneParams" /> are set. Allocates the grid the first time it is needed.
    /// </summary>
    public void Prepare(ref SceneParam sceneParams, bool orthographic)
    {
        var wanted = !_disposed && !orthographic && RenderSettings.Viewport.Viewport_Light_Clusters &&
                     (sceneParams.MapLightCount > 0 || sceneParams.IrradianceVolumeCount > 0);

        if (wanted && _allocation == null)
        {
            _allocation = SceneRenderer.MaterialBufferAllocator?.Allocate(ClusterCount * Stride * RowSize, (int)RowSize);

            // Empty clusters until the first build, for anything that reads the grid before it
            _allocation?.FillBuffer(new uint[ClusterCount * Stride * 4]);
        }

        Built = wanted && _allocation != null;

        sceneParams.LightClusterStart = Built ? _allocation.AllocationStart / RowSize : 0;
        sceneParams.LightClustersBuilt = Built ? 1u : 0u;
        sceneParams.LightClusterDepth = new Vector4(NearDepth,
            (ClustersZ - 1) / MathF.Log2(FarDepth / NearDepth), LastSliceDepth, 0.0f);
    }

    /// <summary>
    ///     Builds the grid from the scene params uploaded this frame, ahead of the scene's draws on
    ///     <paramref name="cl" />. Nothing is recorded while the grid isn't read.
    /// </summary>
    public void Dispatch(GraphicsDevice gd, CommandList cl)
    {
        if (!Built || _disposed)
        {
            return;
        }

        var materials = SceneRenderer.MaterialBufferAllocator;
        if (materials == null)
        {
            return;
        }

        ResourceFactory factory = gd.ResourceFactory;

        Layout ??= factory.CreateResourceLayout(new ResourceLayoutDescription(
            new ResourceLayoutElementDescription("SceneParams", VkDescriptorType.UniformBuffer, VkShaderStageFlags.Compute),
            new ResourceLayoutElementDescription("Materials", VkDescriptorType.StorageBuffer, VkShaderStageFlags.Compute)));

        Compute ??= new ComputePass("LightClusters", new[] { Layout }, 64);

        // An earlier queue on this list may have left its framebuffer's pass open, and a barrier can't be recorded in one
        cl.EndActiveRenderPass();

        materials.RecordShaderWrite(cl, buffer =>
        {
            if (_set == null || !ReferenceEquals(buffer, _boundBuffer))
            {
                if (_set != null)
                {
                    SceneRenderer.DisposeAfterFramesInFlight(_set);
                }

                _set = factory.CreateResourceSet(new ResourceSetDescription(Layout, _pipeline.SceneParamBuffer, buffer));
                _set.Name = "Light Clusters";
                _boundBuffer = buffer;
            }

            // The scene params and the tables are written by transfers; the last frame's draws may still read the grid
            cl.Barrier(VkPipelineStageFlags2.Transfer | VkPipelineStageFlags2.FragmentShader,
                VkAccessFlags2.TransferWrite | VkAccessFlags2.ShaderRead,
                VkPipelineStageFlags2.ComputeShader,
                VkAccessFlags2.UniformRead | VkAccessFlags2.ShaderRead | VkAccessFlags2.ShaderWrite);

            Compute.Dispatch(gd, cl, new[] { _set }, ClusterCount);

            cl.Barrier(VkPipelineStageFlags2.ComputeShader, VkAccessFlags2.ShaderWrite,
                VkPipelineStageFlags2.FragmentShader, VkAccessFlags2.ShaderRead);
        });
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Built = false;

        if (_set != null)
        {
            SceneRenderer.DisposeAfterFramesInFlight(_set);
            _set = null;
        }

        // Frames in flight may still read the grid
        if (_allocation != null)
        {
            SceneRenderer.DisposeAfterFramesInFlight(_allocation);
            _allocation = null;
        }

        _boundBuffer = null;
    }
}
