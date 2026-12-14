// Adapted from XA Slave (https://github.com/xa-io/XA-Slave),
// XASlave/Services/ExpertDeliveryUnlockService.cs at v0.0.0.78 (commit 91b537f),
// licensed AGPL-3.0-or-later.
// Modified 2026-12-14 for a standalone plugin: localization removed, the selectable
// rank floor replaced by a fixed Captain floor, and the no-op try/catch dropped.

using System;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace XpertDeliveroo;

/// <summary>
/// Hooks PlayerState.GetGrandCompanyRank. While enabled the client reads Captain;
/// disabling the hook returns the real rank again. Purely local: the server keeps
/// your real rank throughout.
/// </summary>
internal unsafe sealed class RankFloorHook : IDisposable
{
    // Grand Company rank 11 is Captain, the highest rank a player can reach.
    public const byte CaptainRank = 11;

    private const string DisabledStatus = "Disabled - the game shows your real rank.";
    private const string EnabledStatus = "Enabled - the game shows your rank as Captain.";
    private const string MissingHookStatus = "Unavailable - PlayerState.GetGrandCompanyRank hook is missing.";

    private delegate byte GetGrandCompanyRankDelegate(PlayerState* playerState);

    private readonly IGameInteropProvider interopProvider;
    private readonly IPluginLog log;

    private Hook<GetGrandCompanyRankDelegate>? hook;
    private bool initialized;

    public RankFloorHook(IGameInteropProvider interopProvider, IPluginLog log)
    {
        this.interopProvider = interopProvider;
        this.log = log;
    }

    public bool IsEnabled { get; private set; }

    public string StatusText { get; private set; } = DisabledStatus;

    public bool SetEnabled(bool value)
    {
        if (value == IsEnabled)
            return IsEnabled;

        if (!value)
        {
            IsEnabled = false;
            DisableHook();
            StatusText = DisabledStatus;
            return false;
        }

        EnsureInitialized();
        if (hook == null)
        {
            StatusText = MissingHookStatus;
            return false;
        }

        hook.Enable();
        IsEnabled = true;
        StatusText = EnabledStatus;
        return true;
    }

    public void Dispose()
    {
        IsEnabled = false;
        DisableHook();

        if (hook is { IsDisposed: false })
            hook.Dispose();

        hook = null;
        StatusText = DisabledStatus;
    }

    private void EnsureInitialized()
    {
        if (initialized)
            return;

        initialized = true;

        try
        {
            var address = (nint)PlayerState.Addresses.GetGrandCompanyRank.Value;
            if (address == nint.Zero)
                return;

            hook = interopProvider.HookFromAddress<GetGrandCompanyRankDelegate>(address, GetGrandCompanyRankDetour);
        }
        catch (Exception ex)
        {
            log.Warning(ex, "Failed to create the PlayerState.GetGrandCompanyRank hook.");
        }
    }

    private void DisableHook()
    {
        if (hook is { IsDisposed: false, IsEnabled: true })
            hook.Disable();
    }

    private byte GetGrandCompanyRankDetour(PlayerState* playerState)
    {
        var original = hook?.OriginalDisposeSafe(playerState) ?? 0;
        return Math.Max(original, CaptainRank);
    }
}
