using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using StudioCore.Renderer;
using System.Numerics;

namespace StudioCore.Editors.TextureViewer;

public class TexDisplayViewport
{
    public TexEditorView Parent;
    public ProjectEntry Project;

    public TexDisplayViewport(TexEditorView view, ProjectEntry project)
    {
        Parent = view;
        Project = project;
    }

    /// <summary>
    /// The main UI for the file container list view
    /// </summary>
    public void Display()
    {
        DisplayHeader();

        // The texture scrolls under the header
        ImGui.BeginChild("TextureViewerImage", new Vector2(0, 0), ImGuiChildFlags.None,
            ImGuiWindowFlags.AlwaysHorizontalScrollbar | ImGuiWindowFlags.AlwaysVerticalScrollbar);

        DisplayImage();

        ImGui.EndChild();
    }

    /// <summary>The viewer's header: the cog, then the zoom and export actions, then the zoom level</summary>
    private void DisplayHeader()
    {
        var hasTexture = Parent.Selection.SelectedTexture != null;

        EditorQuickBar.BeginHeader("textureViewer_Viewer");

        CogMenu(hasTexture);
        ImGui.SameLine();

        // Zoom Out
        if (EditorQuickBar.Button(Icons.SearchMinus, "texViewerZoomOut", LOC.Get("TEXVIEW_Cog_Viewer_Zoom_Out_TT")))
            Parent.ZoomState.ZoomOut();
        ImGui.SameLine();

        // Zoom In
        if (EditorQuickBar.Button(Icons.SearchPlus, "texViewerZoomIn", LOC.Get("TEXVIEW_Cog_Viewer_Zoom_In_TT")))
            Parent.ZoomState.ZoomIn();
        ImGui.SameLine();

        // Reset Zoom
        if (EditorQuickBar.Button(Icons.Undo, "texViewerZoomReset", ResetZoomTooltip()))
            Parent.ZoomState.ZoomReset();
        ImGui.SameLine();

        // Export Texture
        if (EditorQuickBar.Button(Icons.Download, "texViewerExport", ExportTooltip(), hasTexture))
            Parent.ToolView.TextureExport.ExportTextureHandler();
        ImGui.SameLine();

        ImGui.AlignTextToFramePadding();
        ImGui.Text($"{Parent.ZoomState.GetZoomFactorWidth() * 100:0}%");

        EditorQuickBar.EndHeader();
    }

    private void CogMenu(bool hasTexture)
    {
        if (!EditorQuickBar.CogMenu("textureViewerCogMenu"))
            return;

        // Actions
        if (EditorQuickBar.MenuItem("TEXVIEW_Cog_Viewer_Zoom_In", "texViewerCogZoomIn", LOC.Get("TEXVIEW_Cog_Viewer_Zoom_In_TT")))
            Parent.ZoomState.ZoomIn();

        if (EditorQuickBar.MenuItem("TEXVIEW_Cog_Viewer_Zoom_Out", "texViewerCogZoomOut", LOC.Get("TEXVIEW_Cog_Viewer_Zoom_Out_TT")))
            Parent.ZoomState.ZoomOut();

        if (EditorQuickBar.MenuItem("TEXVIEW_Cog_Viewer_Zoom_Reset", "texViewerCogZoomReset", ResetZoomTooltip(),
            shortcut: InputManager.GetHint(KeybindID.TextureViewer_Reset_Zoom_Level)))
            Parent.ZoomState.ZoomReset();

        if (EditorQuickBar.MenuItem("TEXVIEW_Tools_Action_Export_Texture", "texViewerCogExport", ExportTooltip(), hasTexture,
            InputManager.GetHint(KeybindID.TextureViewer_Export_Texture)))
            Parent.ToolView.TextureExport.ExportTextureHandler();

        ImGui.Separator();

        // Toggles: the layout overlay
        EditorQuickBar.Checkbox("TEXVIEW_Layout_Show_Cells", "texViewerCogShowCells",
            ref CFG.Current.TextureViewer.TextureViewerLayout_ShowCells, "TEXVIEW_Layout_Show_Cells_TT");

        EditorQuickBar.Checkbox("TEXVIEW_Layout_Show_Names", "texViewerCogShowNames",
            ref CFG.Current.TextureViewer.TextureViewerLayout_ShowNames, "TEXVIEW_Layout_Show_Names_TT");

        ImGui.EndPopup();
    }

    private static string ResetZoomTooltip() =>
        LOC.Get("TEXVIEW_Cog_Viewer_Zoom_Reset_TT", InputManager.GetHint(KeybindID.TextureViewer_Reset_Zoom_Level));

    private static string ExportTooltip() =>
        LOC.Get("TEXVIEW_Cog_Viewer_Export_TT", CFG.Current.TextureViewer.TextureViewerToolbar_ExportTextureLocation);

    private void DisplayImage()
    {
        Parent.Selection.TextureViewWindowPosition = ImGui.GetWindowPos();
        Parent.Selection.TextureViewScrollPosition = new Vector2(ImGui.GetScrollX(), ImGui.GetScrollY());

        if (Parent.Selection.ViewerTextureResource != null)
        {
            TextureResource texRes = Parent.Selection.ViewerTextureResource;

            if (texRes != null && texRes.GPUTexture != null)
            {
                Vector2 size = GetImageSize(texRes, true);

                var textureId = new ImTextureID(texRes.GPUTexture.TexHandle);
                ImGui.Image(textureId, size);

                // Shoebox layout cells over the image (T5); the image's rect replaces the old fixed-offset mapping
                var imageMin = ImGui.GetItemRectMin();
                Parent.LayoutEditor.DrawOverlay(imageMin, size, GetImageSize(texRes, false));
            }
        }
    }

    /// <summary>
    /// Get the image resolution for the passed texture resource.
    /// </summary>
    public Vector2 GetImageSize(TextureResource texRes, bool includeZoomFactor)
    {
        Vector2 size = new Vector2(0, 0);

        if (texRes.GPUTexture != null)
        {
            var Width = texRes.GPUTexture.Width;
            var Height = texRes.GPUTexture.Height;

            if (Height != 0 && Width != 0)
            {
                if (includeZoomFactor)
                {
                    size = new Vector2(
                        (Width * Parent.ZoomState.GetZoomFactorWidth()), 
                        (Height * Parent.ZoomState.GetZoomFactorHeight()));
                }
                else
                {
                    size = new Vector2(Width, Height);
                }
            }
        }

        return size;
    }

    /// <summary>
    /// Match the cursor position to an icon position from the shoebox layout file
    /// </summary>
    public (string, bool) MatchMousePosToIcon(SubTexture entry, Vector2 relativePos)
    {
        var cursorPos = relativePos;

        var SubTexName = entry.Name.Replace(".png", "");

        var success = false;

        float Xmin = float.Parse(entry.X, System.Globalization.CultureInfo.InvariantCulture);
        float Xmax = (Xmin + float.Parse(entry.Width, System.Globalization.CultureInfo.InvariantCulture));
        float Ymin = float.Parse(entry.Y, System.Globalization.CultureInfo.InvariantCulture);
        float Ymax = (Ymin + float.Parse(entry.Height, System.Globalization.CultureInfo.InvariantCulture));

        if (cursorPos.X > Xmin && cursorPos.X < Xmax && cursorPos.Y > Ymin && cursorPos.Y < Ymax)
        {
            success = true;
        }

        return (SubTexName, success);
    }

    /// <summary>
    /// Get the relative position of the cursor in relation to the loaded image. 
    /// </summary>
    public Vector2 GetRelativePosition(Vector2 imageSize, Vector2 windowPos, Vector2 scrollPos)
    {
        Vector2 relativePos = new Vector2(0, 0);

        var fixedX = 3;
        var fixedY = 24;
        var cursorPos = ImGui.GetMousePos();

        // Account for window position and scroll
        relativePos.X = cursorPos.X - ((windowPos.X + fixedX) - scrollPos.X);
        relativePos.Y = cursorPos.Y - ((windowPos.Y + fixedY) - scrollPos.Y);

        // Account for zoom
        relativePos.X = relativePos.X / Parent.ZoomState.GetZoomFactorWidth();
        relativePos.Y = relativePos.Y / Parent.ZoomState.GetZoomFactorHeight();

        return relativePos;
    }
}
