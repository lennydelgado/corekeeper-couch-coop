# Couch Co-op for Core Keeper

**Local split-screen co-op for Core Keeper**: two players, two controllers, one screen (your TV). Each player has their own character, inventory and camera, exactly like two players online.

The repository also contains **NotProton Fixes**, a separate optional mod that makes Core Keeper playable on **macOS through NotProton** (Steam + CrossOver).

🇫🇷 [Version française](README.fr.md)

---

## Features

**Couch Co-op** (all platforms)
- **Controller picker** in the style of FIFA: push your controller left (P1) or right (P2). Each window only listens to its own controller.
- **One-button split screen**: starts the official dedicated server in the background with one of your worlds, then opens a second game window for P2.
- **Seamless layout**: borderless windows, P2 on top and P1 at the bottom (or side by side). The render is widened to fill each half, so there are **no black bars**.
- **"Join With IP" pre-filled** in both windows, so you only have to press *Join*.
- **Both players are admins** of the local server.
- **Separate P2 saves**: characters and game settings. P2's music is muted by default, but sound effects stay on.
- **In-game hub drawn with the game's own fonts and UI frames**, usable with a controller (TV / Steam Deck friendly), in English and French.
- **Zoom per window**: Auto or x1 to x4, set separately by P1 and P2 (P2 opens its own options with Select + Start or F8). Always an integer scale, so the world stays crisp. The game's UI and the mod's menus keep a readable size whatever the zoom. Zooming out stops at the area the game keeps loaded around the camera (about 40 x 26 tiles): past it, the map and its light are not computed. On a 16:9 screen split top / bottom, that is x4.
- **Smooth split screen**: both windows run at the same frame rate (60 by default) with low input latency, even the one without focus.

**NotProton Fixes** (macOS + NotProton only; does nothing elsewhere)
- Skips the game's Steam Cloud sync, which crashes the first load under NotProton.
- Fixes saving: under NotProton's Wine, `File.Exists` lies and `File.Delete`/`Replace` fail, so saves never got written.
- Keeps the game running when macOS takes focus away.
- Also works inside the dedicated server.

## Requirements
- Core Keeper 1.3 (Steam).
- For split screen, the free **Core Keeper Dedicated Server** (Steam › Library › Tools), installed in the same Steam library as the game.
- Two controllers.

## Installation

### Windows *(untested — feedback welcome)*
1. Download `CouchCoop-<version>.zip` and extract it.
2. Copy the `CouchCoop` folder to `…\steamapps\common\Core Keeper\CoreKeeper_Data\StreamingAssets\Mods\`, or run `scripts\install-windows.ps1`.

### macOS (NotProton)
First time on Mac? Read the full guide: [docs/MACOS.md](docs/MACOS.md).

1. Download `CoreKeeper-CouchCoop-macOS-<version>.zip` and extract it.
2. With the game closed, double-click `INSTALL-macOS.command`.

This installs both mods in the game, NotProton Fixes in the dedicated server, and the NotProton loader workaround.

### Linux / Steam Deck (Proton) *(untested)*
Same as Windows: copy `CouchCoop` into `CoreKeeper_Data/StreamingAssets/Mods/`.

> The game may show a warning that mods are active. That is expected.

## Playing in split screen

| | Controller | Keyboard |
|---|---|---|
| Open the hub | hold **Select + Start** (or both stick clicks, **L3 + R3**) for 1 s | **F8** |
| Switch tab | **LB / RB** | Q / E |
| Start split screen | hub › *Split screen* › *Start* | **F9** |
| Half screen ⇄ full screen | hub › *Split screen* | **F10** |
| Copy connection info | hub › *Split screen* | **F6** |
| Show/hide connection card | hub › *Options* › *Connection card* | **F7** |

1. In the main menu, open the hub. On the *Controllers* tab, move one controller to **P1** (left) and the other to **P2** (right), then press **A**.
2. Start split screen. The local server boots; the first time, it takes up to a minute while it loads your world. **The P2 window opens once the server is ready.**
3. In **each** window, go to **Join Game**. *Join With IP* is already filled in, so press **Join**.
4. Play! When P1 quits the game, the server stops cleanly and saves the world.

### About the world
- The first time, a solo world (`Duo-sourceWorld`, slot `0` by default) is **copied** to the local server.
- From then on, the co-op world lives in `…/Pugstorm/Core Keeper/CouchCoop/Server/` and is separate from your solo save.

### Worlds
Split screen plays on the local server's own worlds, kept apart from your solo worlds. The first time, the server gets a copy of one of your solo worlds (`Duo-sourceWorld`, slot 0 by default), or generates a new one if you have none. The hub's *Worlds* tab manages them (stop split screen first for everything but renaming):
- **Server world**: the one split screen loads (left / right). The server can keep up to 30.
- **Rename**: type the new name on the keyboard. Players see it when they join, and the solo world gets it when you bring it back.
- **New world** (from the title screen): opens the game's world creation menu. Name, mode, seed, generation settings and content are all kept for the server, which generates the world the next time split screen starts. One limit: a Creative world keeps the normal map, as the dedicated server does not generate the creative map.
- **Bring "…" back to solo**: copies the server world over the solo world it came from, or into a free slot. Your progress together then shows up in your solo world list, named `Coop: <name>` so you can tell it is a Couch Co-op world (the prefix is removed again when you add it back to the server).
- **Add from solo**: copies a solo world to the server as a new world. Nothing on the server is replaced.

Bringing a world back and adding one ask for A twice. Bringing a world back saves the solo world it replaces first (`…/CouchCoop/Backups`).

## Settings
Edit them in the hub's *Options* tab. They are stored through the game's official mod config API in `…/Pugstorm/Core Keeper/Steam/<id>/mods/<Mod>/`.

| Setting | Default | |
|---|---|---|
| `Duo-layout` | `stacked` | `stacked` (P2 top / P1 bottom) or `side` (P1 left / P2 right) |
| `Duo-fillWindow` | `true` | Widen the render instead of black bars |
| `Duo-muteJ2Music` | `true` | Mute P2's music only |
| `Duo-autoFillJoin` | `true` | Pre-fill *Join With IP* |
| `Duo-sourceWorld` | `0` | Solo world copied into the server the first time, and the one *Add from solo* offers |
| `Duo-serverWorld` | `0` | Server world split screen loads (set in the *Worlds* tab) |
| `Duo-serverPassword` | random | Local server password |
| `Display-scale` | `0` | P1 world zoom: `0` = auto, `1`-`4` = fixed |
| `Display-scaleP2` | `0` | P2 world zoom, set from the P2 window |
| `Performance-fpsLimit` | `60` | Frame rate cap of each window in split screen (`0` = game setting) |
| `Controllers-autoOpenSelector` | `true` | Open the hub when a new controller appears |
| `NotProtonFixes` › `safeWrites`, `skipCloudSync` | `auto` | `auto` (only under Wine), `on`, `off` |

## How it works
- **Why a dedicated server?** The Steam client can only host through Steam's relay, and both windows use the same Steam account. The official dedicated server accepts direct IP connections (`-port`), so both windows connect to it on `127.0.0.1`.
- **Two instances, one license.** P2 is a second instance of the game launched by the mod. This is the same approach other split-screen tools use. It is not officially endorsed by Pugstorm.
- **Limits.** Split screen stays a same-couch feature:
  - it needs the Steam version of the game, owned by the account that runs it;
  - the local server takes 2 players and only listens on `127.0.0.1`;
  - only P1 can open the P2 window, once per launch, and P2 closes when P1 quits;
  - the P2 window can only join that local server: no solo game, no hosting, no other server.
- **Mod permissions.** Both mods are precompiled DLLs that require `accessesExtraAssemblies` and `skipSafetyChecks`. They use Harmony (shipped with the game), call Win32 to place windows, and start processes: the dedicated server and the P2 window. The full source code is in this repository.

## Troubleshooting
- **Logs**:
  - P1: `…/Pugstorm/Core Keeper/Player.log`
  - P2: `…/Core Keeper/J2/Player.log`
  - Server: `…/CouchCoop/Server/CoreKeeperServerLog.txt`
  - Mod lines start with `[CouchCoop]` / `[NotProtonFixes]`.
- **World backups**: each time split screen starts, the server world is copied to `…/CouchCoop/Backups/session/1` to `5` (the oldest is replaced). To restore one, close the game and copy `world.gzip` (and `world.worldinfo`) back over the paths written in its `about.txt`.
- **P1 crashed**: the P2 window notices it, asks the server to save and stop, and closes. If the server it started is still running next time, split screen reuses it (a dedicated server you run yourself is never touched).
- **P2 window stuck on a black screen**: P1 closes and restarts a P2 window that stops answering for a minute. If it keeps happening, use *Restart P2 window* in the hub (or Shift+F9).
- **macOS: "mod load failed"**: run the installer again. It re-applies the NotProton loader workaround.
- **Display issues** (black bars, blurry text): press **F11** in the affected window, then share `Player.log`. It lists every camera and its render size.

## Building from source
```bash
scripts/build.sh            # needs the .NET SDK (macOS: brew install dotnet) and the game installed
scripts/install-macos.sh    # macOS: build + install
scripts/package.sh          # release archives in dist/
```
On Windows, use `dotnet build src/CouchCoop -c Release -p:GameDir="…\Core Keeper"`. The game's assemblies are referenced from your install and are never redistributed.

## License
MIT — see [LICENSE](LICENSE). Core Keeper is © Pugstorm / Fireshine Games. This project is not affiliated with them.
