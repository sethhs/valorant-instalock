<p align="center">
  <img src="docs/banner.png" alt="Instalock" width="100%">
</p>

<p align="center">
  <a href="../../releases/latest"><img src="https://img.shields.io/badge/download-latest-FF4655?style=for-the-badge&logo=windows&logoColor=white" alt="Download latest"></a>
  <img src="https://img.shields.io/badge/windows-10%20%7C%2011-1A1A1A?style=for-the-badge" alt="Windows 10 | 11">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-1A1A1A?style=for-the-badge" alt="MIT license"></a>
</p>

<p align="center">
  <b>Agent Instalocker for VALORANT on Windows.</b><br>
  Pick your agent, press <b>LOCK IN</b>, and Instalock grabs them the second agent select opens.
</p>

<p align="center">
  <img src="docs/screenshot.png" alt="Instalock window" width="760">
</p>

## Features

- **Two modes.** Cursor assist moves your mouse and you click. API mode locks your agent for you.
- **Favorites.** Star an agent and Instalock locks them every game until you press STOP.
- **Any setup.** Works at any resolution, on any monitor, and in Deathmatch.
- **Knows when to stop.** Skips agents you don't own, waits if you tab out, and backs off if you take over.
- **Light on resources.** About 5 ms of CPU per scan and under 60 MB of RAM.
- **Remembers you.** Your agent, mode, filter and stars come back next time.

## Download

Grab `Instalock-vX.Y.Z-win-x64.zip` from the [latest release](../../releases/latest), unzip it anywhere and open `Instalock.exe`. There's nothing else to install.

Updating? Close Instalock, then unzip the new version over the old one. Your settings and stars are kept.

> [!NOTE]
> The exe isn't code-signed, so Windows may show **"Windows protected your PC"** the first time. Click **More info**, then **Run anyway**.

**Requirements:** Windows 10 or 11 (64-bit) and VALORANT.

## How to use

1. Open Instalock and pick your agent. Search, or use the role filters.
2. Choose a mode at the bottom.
3. Press **LOCK IN** and go queue. Instalock waits in the background.
4. Press **F8** to stop at any time, even in game.

### Lock once or every game

<img src="docs/favorites.png" alt="Starred agent" width="380" align="right">

By default Instalock locks your agent once and then stops on its own.

Hover an agent and click the **star** in the corner to make them a favorite. A starred agent gets locked **every game** until you press STOP. You can star as many agents as you like.

<br clear="right">

## Modes

| | 🖱️ Cursor assist | ⚡ API · risky |
| --- | --- | --- |
| **What it does** | Finds agent select on your screen and moves your cursor to your agent, then to LOCK IN. **You click.** | Talks to the Riot client on your PC and locks your agent for you |
| **Speed** | As fast as you click | A split second after picks open |
| **Deathmatch** | ✅ | ❌ |
| **Risk** | Lower | Higher |

<p align="center">
  <img src="docs/api-mode.png" alt="API mode" width="620">
</p>

## What the status pill means

The pill in the top right always tells you what Instalock is doing.

<p align="center">
  <img src="docs/status-messages.png" alt="Status messages" width="760">
</p>

## Where things go

| What | Where |
| --- | --- |
| The app | Wherever you unzipped it |
| Your settings and stars | `%LOCALAPPDATA%\Instalock` |
| Cached agent pictures | `%LOCALAPPDATA%\Instalock\cache` |

## Is this allowed?

> [!WARNING]
> **Use at your own risk.** Riot's rules don't allow third-party tools that automate gameplay, and instalockers count. Instalock doesn't touch game memory, doesn't inject anything and doesn't fake mouse clicks, but API-mode locks are visible to Riot's servers and any account can be banned. Don't use it on an account you'd hate to lose.

## FAQ

<details>
<summary><b>Does it work if I don't own the agent?</b></summary>
<br>
No. Cursor assist sees the padlock and shows <code>NOT OWNED - PICK BY HAND</code>. In API mode Riot rejects the lock, and Instalock tells you to pick by hand.
</details>

<details>
<summary><b>What if someone else takes my agent first?</b></summary>
<br>
Instalock tries a few times, then tells you to pick by hand so you can choose someone else.
</details>

<details>
<summary><b>Will it move my mouse during a match?</b></summary>
<br>
No. It has to see agent select 3 scans in a row before it does anything, and it only scans the monitor VALORANT is on.
</details>

<details>
<summary><b>Does it send anything over the internet?</b></summary>
<br>
It downloads agent pictures from <a href="https://valorant-api.com">valorant-api.com</a>, and in API mode it talks to the Riot client. Nothing else is sent anywhere.
</details>

<details>
<summary><b>How do I uninstall it?</b></summary>
<br>
Delete the folder you unzipped it into, then delete <code>%LOCALAPPDATA%\Instalock</code> to remove your settings and cached pictures.
</details>

## Build from source

Needs the [.NET Core 3.1 SDK](https://dotnet.microsoft.com/download/dotnet/3.1) on Windows.

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o release
```

This writes `Instalock.exe` to `release\`.

<details>
<summary><b>Built-in checks</b></summary>
<br>

| Command | What it does |
| --- | --- |
| `Instalock.exe --selftest` | Loads the agent data and checks it |
| `Instalock.exe --findtest testdata\select-duelist.png Jett,Omen` | Runs detection on a screenshot at 720p, 1080p, 1440p and 4K |
| `Instalock.exe --bench` | Measures CPU and memory per scan |
| `Instalock.exe --apitest` | Checks the connection to the Riot client |
| `Instalock.exe --shot out.png [status]` | Saves a picture of the window |

</details>

## License

[MIT](LICENSE)

<sub>Instalock isn't endorsed by Riot Games and doesn't reflect the views or opinions of Riot Games or anyone officially involved in producing or managing Riot Games properties. Riot Games and all associated properties are trademarks or registered trademarks of Riot Games, Inc.</sub>
