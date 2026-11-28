using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using StudioCore.Editors.ModelEditor;
using StudioCore.Editors.Viewport;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Veldrid;
using Vortice.Vulkan;

namespace StudioCore.Application;

public static class ThumbnailCapture
{
    public static void CaptureThumbnail(ModelEditorView view, string modelName)
    {
        // The MSB assets folder (Smithbox.Data/Assets/MSB); thumbnails go in <game>/Thumbnails under it. Asked once
        // per session, as this runs per model.
        var msbAssetsFolder = DeveloperFolders.Pick("DEV_Folder_Thumbnail_Output");
        if (msbAssetsFolder == null)
            return;

        var curProject = view.Project;
        var saveDir = Path.Join(msbAssetsFolder, ProjectUtils.GetGameDirectory(curProject), "Thumbnails");

        if(!Directory.Exists(saveDir))
        {
            Directory.CreateDirectory(saveDir);
        }

        var filePath = Path.Join(saveDir, $"{modelName}.png");

        if (view.ViewportWindow.Viewport is VulkanViewport vulkanViewport)
        {
            //CaptureViewport(vulkanViewport, filePath);
        }

        //Smithbox.Log(typeof(ThumbnailCapture), $"Saved thumbnail for {modelName}");
    }

}
