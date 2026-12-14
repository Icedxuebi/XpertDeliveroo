using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace XpertDeliveroo;

public sealed class Plugin : IDalamudPlugin
{
    private const string CommandName = "/unlockexpert";
    private const string ChatPrefix = "[xpertdeliveroo] ";

    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IGameInteropProvider GameInterop { get; private set; } = null!;
    [PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;
    [PluginService] internal static IChatGui ChatGui { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;

    private readonly WindowSystem windowSystem = new("XpertDeliveroo");
    private readonly ConfigWindow configWindow;

    public Plugin()
    {
        RankHook = new RankFloorHook(GameInterop, Log);

        configWindow = new ConfigWindow(this);
        windowSystem.AddWindow(configWindow);

        PluginInterface.UiBuilder.Draw += windowSystem.Draw;
        PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi += ToggleConfigUi;

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "on|off - show your GC rank as Captain, or go back to your real rank. No argument opens the window.",
        });
    }

    internal RankFloorHook RankHook { get; }

    internal bool SetEnabled(bool value) => RankHook.SetEnabled(value);

    public void Dispose()
    {
        CommandManager.RemoveHandler(CommandName);
        PluginInterface.UiBuilder.Draw -= windowSystem.Draw;
        PluginInterface.UiBuilder.OpenConfigUi -= ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleConfigUi;
        windowSystem.RemoveAllWindows();
        RankHook.Dispose();
    }

    private void ToggleConfigUi() => configWindow.Toggle();

    private void OnCommand(string command, string args)
    {
        switch (args.Trim().ToLowerInvariant())
        {
            case "":
                ToggleConfigUi();
                break;
            case "on":
                SetEnabled(true);
                ChatGui.Print(ChatPrefix + RankHook.StatusText);
                break;
            case "off":
                SetEnabled(false);
                ChatGui.Print(ChatPrefix + RankHook.StatusText);
                break;
            default:
                ChatGui.PrintError($"{ChatPrefix}Usage: {CommandName} on|off");
                break;
        }
    }
}
