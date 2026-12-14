using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;

namespace XpertDeliveroo;

internal sealed class ConfigWindow : Window
{
    private const string ImageResource = "XpertDeliveroo.Images.huss.png";
    private const float ImageWidth = 320f;
    private const string Credit = "Made by Icedxuebi";

    private readonly Plugin plugin;

    public ConfigWindow(Plugin plugin)
        : base("xpertdeliveroo###XpertDeliverooConfig", ImGuiWindowFlags.AlwaysAutoResize)
    {
        this.plugin = plugin;
    }

    public override void Draw()
    {
        var enabled = plugin.RankHook.IsEnabled;
        if (ImGui.Checkbox("Enable plugin", ref enabled))
            plugin.SetEnabled(enabled);

        ImGui.Text("Status: " + plugin.RankHook.StatusText);
        ImGui.TextDisabled("Always starts disabled when the plugin loads.");

        var image = Plugin.TextureProvider
            .GetFromManifestResource(typeof(Plugin).Assembly, ImageResource)
            .GetWrapOrDefault();
        if (image != null)
        {
            var width = ImageWidth * ImGuiHelpers.GlobalScale;
            CenterNextItem(width);
            ImGui.Image(image.Handle, new Vector2(width, width * image.Height / image.Width));
        }

        CenterNextItem(ImGui.CalcTextSize(Credit).X);
        ImGui.TextDisabled(Credit);
    }

    // Moves the cursor so an item of the given width sits in the middle of the window.
    private static void CenterNextItem(float itemWidth)
    {
        var available = ImGui.GetContentRegionAvail().X;
        if (available > itemWidth)
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + ((available - itemWidth) * 0.5f));
    }
}
