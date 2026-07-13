# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project overview

`Steam_kos` is a Unity project (product name `Steam_kos`, company `DefaultCompany` — neither has been customized from the Unity template yet). It is in an early/scaffolding state: the 2D + URP template packages are installed, three scenes exist, and there is exactly one C# script (`StartSceneController`, currently an empty class body with no `MonoBehaviour` base and no members). There is no git repository initialized in this directory and no README.

Do not assume architecture, gameplay systems, or conventions beyond what's described here — most of the project has not been built yet. As real scripts and systems are added, prefer extending this file with the patterns that emerge rather than guessing ahead of the code.

## Environment

- Unity Editor version: **6000.0.27f1** (Unity 6) — pinned in `ProjectSettings/ProjectVersion.txt`. Opening the project with a different Unity Editor/Hub version will prompt an upgrade; avoid doing so unless asked.
- Render pipeline: Universal Render Pipeline (URP) 2D, via `com.unity.feature.2d` and `com.unity.render-pipelines.universal`. Pipeline assets live in `Assets/Settings/` (`UniversalRP.asset`, `Renderer2D.asset`).
- Input: the new Input System package (`com.unity.inputsystem`) is installed — use it instead of the legacy `Input` class for any new input code.
- Also installed: `com.unity.visualscripting`, `com.unity.timeline`, `com.unity.test-framework`, `com.unity.collab-proxy`.
- IDE: the repo is set up for VS Code + the Unity extension (`visualstudiotoolsforunity.vstuc`, see `.vscode/extensions.json`). `.vscode/launch.json` defines an "Attach to Unity" debug configuration. `Assembly-CSharp.csproj` / `Steam_kos.sln` are Unity-generated — don't hand-edit them; regenerate from the Unity Editor (Preferences → External Tools → Regenerate project files) if they get out of sync with `Assets/`.

## Working in this codebase

- There is no CLI build. Unity projects are built and run through the Unity Editor (Open Project → this folder) or via Unity's batchmode/CLI (`Unity.exe -batchmode -projectPath . -executeMethod <Method> -quit`) if scripted automation is ever added — no such automation exists yet.
- Tests: the Unity Test Framework package is present but no test assemblies/scripts exist yet. When adding tests, they run via the Unity Test Runner window (Window → General → Test Runner) or `Unity.exe -runTests -projectPath . -testResults <path>` in batchmode; PlayMode vs EditMode tests each need their own asmdef.
- Scripts live under `Assets/Scripts/`; there is no subfolder structure yet, so don't assume a layering convention (e.g. `Managers/`, `UI/`) exists until scripts start being added and a pattern is visible.
- Scenes: `Assets/Scenes/Start.unity` and `Assets/Scenes/Battle.unity` are currently just a default Main Camera with no attached scripts — they are placeholders for the intended "start screen" / "battle" flow implied by their names, not yet implemented. `SampleScene.unity` is the unmodified Unity default scene.
- `Library/`, `Temp/`, `Logs/`, `UserSettings/`, and `obj/` are Unity-generated caches/artifacts — never edit or rely on their contents, and don't propose committing them.
- Every asset (`.cs`, `.unity`, `.asset`, folders, etc.) has a paired `.meta` file holding its GUID; when adding, renaming, or moving assets, keep the `.meta` file with it (Unity regenerates them for genuinely new files, but a mismatched/missing `.meta` for a moved file breaks references in scenes/prefabs).
