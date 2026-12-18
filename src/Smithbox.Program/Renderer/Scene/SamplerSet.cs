using Veldrid;
using Vortice.Vulkan;

namespace StudioCore.Renderer;

/// <summary>
///     Helper class that contains descriptor sets and layouts for samplers
/// </summary>
public static class SamplerSet
{
    private static Sampler _linearSampler;
    private static Sampler _anisoLinearSampler;
    private static Sampler _pointClampSampler;
    public static ResourceSet SamplersSet;
    public static ResourceLayout SamplersLayout;

    public static void Initialize(GraphicsDevice d)
    {
        ResourceLayoutDescription layoutdesc = new(
            new ResourceLayoutElementDescription(
                "linearSampler",
                VkDescriptorType.Sampler,
                VkShaderStageFlags.Vertex | VkShaderStageFlags.Fragment,
                VkDescriptorBindingFlags.None),
            new ResourceLayoutElementDescription(
                "anisoLinearSampler",
                VkDescriptorType.Sampler,
                VkShaderStageFlags.Vertex | VkShaderStageFlags.Fragment,
                VkDescriptorBindingFlags.None),
            // Nearest and clamped: FlverShader's textureGather of the D32 shadow map, which may not support linear
            // filtering (a linear sampler on it is only allowed where it does)
            new ResourceLayoutElementDescription(
                "pointClampSampler",
                VkDescriptorType.Sampler,
                VkShaderStageFlags.Vertex | VkShaderStageFlags.Fragment,
                VkDescriptorBindingFlags.None));
        SamplersLayout = d.ResourceFactory.CreateResourceLayout(layoutdesc);

        _linearSampler = d.ResourceFactory.CreateSampler(new SamplerDescription(
            VkSamplerAddressMode.Repeat, VkSamplerAddressMode.Repeat, VkSamplerAddressMode.Repeat,
            VkFilter.Linear, VkFilter.Linear, VkSamplerMipmapMode.Linear,
            null, 0, 0, 15, 0, VkBorderColor.FloatOpaqueBlack
        ));
        _anisoLinearSampler = d.ResourceFactory.CreateSampler(new SamplerDescription(
            VkSamplerAddressMode.Repeat, VkSamplerAddressMode.Repeat, VkSamplerAddressMode.Repeat,
            VkFilter.Linear, VkFilter.Linear, VkSamplerMipmapMode.Linear,
            null, 16, 0, 15, 0, VkBorderColor.FloatOpaqueBlack
        ));

        _pointClampSampler = d.ResourceFactory.CreateSampler(new SamplerDescription(
            VkSamplerAddressMode.ClampToEdge, VkSamplerAddressMode.ClampToEdge, VkSamplerAddressMode.ClampToEdge,
            VkFilter.Nearest, VkFilter.Nearest, VkSamplerMipmapMode.Nearest,
            null, 0, 0, 0, 0, VkBorderColor.FloatOpaqueBlack
        ));

        ResourceSetDescription setdesc = new(SamplersLayout, _linearSampler, _anisoLinearSampler, _pointClampSampler);
        SamplersSet = d.ResourceFactory.CreateResourceSet(setdesc);
    }

    public static void Destory()
    {
        SamplersSet.Dispose();
        SamplersLayout.Dispose();
        _linearSampler.Dispose();
    }
}
