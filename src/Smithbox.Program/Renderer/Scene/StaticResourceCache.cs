using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Veldrid;
using Vortice.Vulkan;

namespace StudioCore.Renderer;

internal static class StaticResourceCache
{
    private static readonly ConcurrentDictionary<GraphicsPipelineDescription, Pipeline> s_pipelines = new();

    private static readonly ConcurrentDictionary<ResourceLayoutDescription, ResourceLayout> s_layouts = new();

    private static readonly ConcurrentDictionary<ShaderSetCacheKey, (Shader, Shader)> s_shaderSets = new();

    // Geometry stages by set name; null for a set that has none, so it is only looked for once
    private static readonly ConcurrentDictionary<string, Shader> s_geometryShaders = new();

    private static readonly ConcurrentDictionary<Texture, TextureView> s_textureViews = new();

    private static readonly ConcurrentDictionary<ResourceSetDescription, ResourceSet> s_resourceSets = new();

    // Set 0, the view's own data: binding 0 the scene params (SceneParam), binding 1 its lighting sets
    // (SceneLightingData, entry 0 the view's own lighting), see SceneParams.glsl and SceneLighting.glsl
    public static readonly ResourceLayoutDescription SceneParamLayoutDescription = new(
        new ResourceLayoutElementDescription("SceneParam", VkDescriptorType.UniformBuffer,
            VkShaderStageFlags.Vertex | VkShaderStageFlags.Fragment),
        new ResourceLayoutElementDescription("SceneLighting", VkDescriptorType.StorageBuffer,
            VkShaderStageFlags.Vertex | VkShaderStageFlags.Fragment));

    public static readonly ResourceLayoutDescription PickingResultDescription = new(
        new ResourceLayoutElementDescription("PickingResult", VkDescriptorType.StorageBuffer,
            VkShaderStageFlags.Vertex | VkShaderStageFlags.Fragment));

    public static Pipeline GetPipeline(ResourceFactory factory, ref GraphicsPipelineDescription desc)
    {
        if (!s_pipelines.TryGetValue(desc, out Pipeline p))
        {
            var created = factory.CreateGraphicsPipeline(ref desc);
            created.Name = desc.ShaderSet.Shaders[0].Name;

            // Pipelines are also built on pool threads (TryGetPipeline), so another may have got there first
            p = s_pipelines.GetOrAdd(desc, created);

            if (!ReferenceEquals(p, created))
            {
                created.Dispose();
            }
        }

        return p;
    }

    // Pipelines being built on pool threads, by description
    private static readonly ConcurrentDictionary<GraphicsPipelineDescription, Lazy<Task>> s_pendingPipelines = new();

    /// <summary>Whether a pipeline is being built on a pool thread (a mesh is waiting on it to be constructed)</summary>
    public static bool PipelinesBuilding => !s_pendingPipelines.IsEmpty;

    /// <summary>
    /// The pipeline if it is built. Otherwise false: it is built on a pool thread (once, however many ask), and
    /// <paramref name="onBuilt"/> runs (on that thread) once it is, or fails, so the caller can ask again. Building a
    /// Vulkan pipeline compiles its shaders, which can take the render thread a second.
    /// </summary>
    public static bool TryGetPipeline(ResourceFactory factory, GraphicsPipelineDescription desc, Action onBuilt, out Pipeline p)
    {
        if (s_pipelines.TryGetValue(desc, out p))
            return true;

        var build = s_pendingPipelines.GetOrAdd(desc, d => new Lazy<Task>(() => Task.Run(() =>
        {
            try
            {
                GetPipeline(factory, ref d);
            }
            catch (Exception e)
            {
                // Asked for again on the render thread, which builds it there (and reports the failure as before)
                Smithbox.LogError(typeof(StaticResourceCache), $"Building pipeline {d.ShaderSet.Shaders?[0]?.Name} failed", e);
            }
            finally
            {
                s_pendingPipelines.TryRemove(d, out _);
            }
        })));

        build.Value.ContinueWith(_ => onBuilt(), TaskScheduler.Default);

        p = null;
        return false;
    }

    public static ResourceLayout GetResourceLayout(ResourceFactory factory, ResourceLayoutDescription desc)
    {
        if (!s_layouts.TryGetValue(desc, out ResourceLayout p))
        {
            p = factory.CreateResourceLayout(ref desc);

            s_layouts.TryAdd(desc, p);
        }

        return p;
    }

    public static (Shader vs, Shader fs) GetShaders(
        GraphicsDevice gd,
        ResourceFactory factory,
        string name)
    {
        SpecializationConstant[] constants = ShaderHelper.GetSpecializations(gd);
        ShaderSetCacheKey cacheKey = new(name, constants);
        if (!s_shaderSets.TryGetValue(cacheKey, out (Shader vs, Shader fs) set))
        {
            set = ShaderHelper.LoadSPIRV(gd, factory, name);
            s_shaderSets.TryAdd(cacheKey, set);
        }

        return set;
    }

    /// <summary>
    ///     The vertex, geometry and fragment stages of a set built with a geometry stage, such as the _wire variants,
    ///     or null when the set wasn't built with one (or at all)
    /// </summary>
    public static Shader[] GetShadersWithGeometry(GraphicsDevice gd, ResourceFactory factory, string name)
    {
        if (!gd.Features.GeometryShader)
        {
            return null;
        }

        Shader gs = s_geometryShaders.GetOrAdd(name, n => ShaderHelper.LoadGeometrySPIRV(factory, n));
        if (gs == null || !ShaderHelper.BytecodeExists(name, VkShaderStageFlags.Vertex) ||
            !ShaderHelper.BytecodeExists(name, VkShaderStageFlags.Fragment))
        {
            return null;
        }

        (Shader vs, Shader fs) = GetShaders(gd, factory, name);

        return new[] { vs, gs, fs };
    }

    public static void DestroyAllDeviceObjects()
    {
        foreach (KeyValuePair<GraphicsPipelineDescription, Pipeline> kvp in s_pipelines)
        {
            kvp.Value.Dispose();
        }

        s_pipelines.Clear();

        foreach (KeyValuePair<ResourceLayoutDescription, ResourceLayout> kvp in s_layouts)
        {
            kvp.Value.Dispose();
        }

        s_layouts.Clear();

        foreach (KeyValuePair<ShaderSetCacheKey, (Shader, Shader)> kvp in s_shaderSets)
        {
            kvp.Value.Item1.Dispose();
            kvp.Value.Item2.Dispose();
        }

        s_shaderSets.Clear();

        foreach (KeyValuePair<string, Shader> kvp in s_geometryShaders)
        {
            kvp.Value?.Dispose();
        }

        s_geometryShaders.Clear();

        foreach (KeyValuePair<Texture, TextureView> kvp in s_textureViews)
        {
            kvp.Value.Dispose();
        }

        s_textureViews.Clear();

        foreach (KeyValuePair<ResourceSetDescription, ResourceSet> kvp in s_resourceSets)
        {
            kvp.Value.Dispose();
        }

        s_resourceSets.Clear();
    }

    internal static TextureView GetTextureView(ResourceFactory factory, Texture texture)
    {
        if (!s_textureViews.TryGetValue(texture, out TextureView view))
        {
            view = factory.CreateTextureView(texture);
            s_textureViews.TryAdd(texture, view);
        }

        return view;
    }

    internal static ResourceSet GetResourceSet(ResourceFactory factory, ResourceSetDescription description)
    {
        if (!s_resourceSets.TryGetValue(description, out ResourceSet ret))
        {
            ret = factory.CreateResourceSet(ref description);
            s_resourceSets.TryAdd(description, ret);
        }

        return ret;
    }
}
