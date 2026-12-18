using Veldrid;
using Vortice.Vulkan;

namespace StudioCore.Renderer;

/// <summary>
///     A copy of a pipeline's scene depth, taken after its opaque draws, so that what is drawn after them can tell
///     how far it is from the scene behind it. Each pipeline draws into a <see cref="SceneTarget" /> of its own, so
///     each has one of these. Shaders read it by index from the global texture pool, at the pixel they are drawing.
///     Two copies are kept and each capture goes into the other one, so the last capture's copy is still there
///     (<see cref="PreviousTextureIndex" />): TAA reads it to tell what moved, instead of copying the depth again.
/// </summary>
public class SceneDepth
{
    private readonly TexturePool.TextureHandle[] Handles = new TexturePool.TextureHandle[2];
    private readonly Texture[] Copies = new Texture[2];

    // The copy the last capture went into, and whether the other holds the capture before it at the same size
    private int Current;
    private bool HasPrevious;

    /// <summary>The index in the global texture pool, or 0 until the first capture</summary>
    public uint TextureIndex => Copies[Current] != null ? Handles[Current]?.TexHandle ?? 0 : 0;

    /// <summary>The copy itself, for a compute pass that binds it in a set of its own, or null until the first capture</summary>
    public Texture Texture => Copies[Current];

    /// <summary>
    ///     The capture before the last one, at the same size, as a global texture pool index; 0 when there is none
    ///     (the first capture, or the first after a resize)
    /// </summary>
    public uint PreviousTextureIndex => HasPrevious ? Handles[Current ^ 1]?.TexHandle ?? 0 : 0;

    /// <summary>
    ///     Gives the pool slots back. The pool retires the copies with them, once frames that may sample them are done.
    /// </summary>
    public void Dispose()
    {
        for (var i = 0; i < 2; i++)
        {
            Handles[i]?.Dispose();
            Handles[i] = null;
            Copies[i] = null;
        }

        HasPrevious = false;
        CapturedOnce = false;
    }

    public void Capture(GraphicsDevice device, CommandList cl, Texture source)
    {
        if (source == null)
        {
            return;
        }

        var next = Current ^ 1;
        var resized = false;

        // Both copies are made at a new size together, so neither holds another size's depth
        for (var i = 0; i < 2; i++)
        {
            if (Copies[i] != null && Copies[i].Width == source.Width && Copies[i].Height == source.Height)
            {
                continue;
            }

            Handles[i] ??= SceneRenderer.GlobalTexturePool.AllocateTextureDescriptor();

            if (Handles[i] == null)
            {
                return;
            }

            TextureDescription description = TextureDescription.Texture2D(source.Width, source.Height, 1, 1, source.Format,
                VkImageUsageFlags.DepthStencilAttachment | VkImageUsageFlags.Sampled | VkImageUsageFlags.TransferDst,
                VkImageCreateFlags.None, VkImageTiling.Optimal, VkSampleCountFlags.Count1);

            Copies[i] = device.ResourceFactory.CreateTexture(ref description);
            Copies[i].Name = $"Scene Depth {i}";

            // The pool retires the texture it held, once frames that may sample it are done
            Handles[i].FillWithGPUTexture(Copies[i]);
            resized = true;
        }

        cl.CopyDepthTexture(source, Copies[next]);

        // The copy just left is the previous one only if it was captured at this size
        HasPrevious = !resized && Copies[Current] != null && CapturedOnce;
        CapturedOnce = true;
        Current = next;
    }

    private bool CapturedOnce;
}
