# xpertdeliveroo

A standalone Dalamud plugin for FINAL FANTASY XIV. It hooks `PlayerState.GetGrandCompanyRank` so that,
while enabled, the game reads your Grand Company rank as Captain. The Expert Delivery entry
can then appear before you reach the rank yourself. Disabling it brings back your real rank.

The change is local only. The client sees a different rank, but the server still has your
real one.

## Install

1. In game, open `/xlsettings` → Experimental → Custom Plugin Repositories.
2. Paste this URL, click the + button, then Save:

   ```text
   https://raw.githubusercontent.com/Icedxuebi/XpertDeliveroo/main/repo.json
   ```

3. Open `/xlplugins`, search for **xpertdeliveroo** and install it. Updates arrive the same way.

Releases: https://github.com/Icedxuebi/XpertDeliveroo/releases. The current one is
[v0.1.0.0](https://github.com/Icedxuebi/XpertDeliveroo/releases/tag/v0.1.0.0); its
`latest.zip` is what the repository URL installs.

## Use

- `/unlockexpert on`: show your rank as Captain
- `/unlockexpert off`: go back to your real rank
- `/unlockexpert`: open the window, which has the same on/off checkbox


## Build (Windows)

1. Install the .NET 10 SDK.
2. Run the game once through XIVLauncher with Dalamud, so the Dalamud dev files exist in
   `%AppData%\XIVLauncher\addon\Hooks\dev\`.
3. `dotnet build -c Release`
4. In game: `/xlsettings` → Experimental → Dev Plugin Locations, add the full path to
   `bin\Release\XpertDeliveroo.dll`, save, then enable it in `/xlplugins` → Dev Tools.

## Build (macOS, compile check only)

With Homebrew's `dotnet@10` and Dalamud's release build unpacked into `~/dalamud-dev`
(from https://goatcorp.github.io/dalamud-distrib/latest.zip):

```sh
DOTNET_ROOT=/opt/homebrew/opt/dotnet@10/libexec DALAMUD_HOME="$HOME/dalamud-dev" \
  /opt/homebrew/opt/dotnet@10/bin/dotnet build -c Release
```

