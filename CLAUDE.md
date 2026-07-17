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
- Tests: the Unity Test Framework package is present but no test assemblies/scripts exist yet.
- Scripts live under `Assets/Scripts/`, organized by folder (`Core/`, `Actor/`, `Player/`, `Enemy/`, `Manager/`) but **not** split into separate assembly definitions (`.asmdef`) — the asmdef split from the original combat core architecture work was deliberately removed, and everything compiles as a single `Assembly-CSharp`. Do not reintroduce `.asmdef` files without asking first. The folder layering is: `Core` (`Assets/Scripts/Core/`, no MonoBehaviour dependency — `FSM/` for `IState`/`StateMachine<TOwner>` (each state instance is created once and registered via `AddState`, then looked up and swapped in by `EActorState` — `ChangeState` never `new`s a state, and no-ops if already in the target state), `Animation/` for the `IAnimationDriver` abstraction), `Actor` (`Assets/Scripts/Actor/` — `ActorBase` holding health/damage/death and the `IAnimationDriver`, `IInputActor` for input-capable actors, `Sensor` for trigger-based ground/wall detection), `Player` (`Assets/Scripts/Player/` — `ActorPlayer : ActorBase, IInputActor`), and `Enemy` (`Assets/Scripts/Enemy/` — `ActorMonster : ActorBase, IEnemyStateContext`). Both `ActorPlayer` and `ActorMonster` compose their FSM via their own `AIFeature : FeatureBase` (added in `SetupFeatures()`, like any other feature) rather than holding a `StateMachine` field directly. Player/Enemy each expose a small `I*StateContext` interface implemented by their `Actor*` `MonoBehaviour`, so state-transition logic is testable against a fake context rather than a real `Animator`/`GameObject`, even without assembly-level test isolation. See `docs/superpowers/specs/2026-07-13-combat-core-architecture-design.md` for the original design (note: the asmdef portion of that design is no longer in effect).
- Scenes: `Assets/Scenes/Start.unity` and `Assets/Scenes/Battle.unity` are currently just a default Main Camera with no attached scripts — they are placeholders for the intended "start screen" / "battle" flow implied by their names, not yet implemented. `SampleScene.unity` is the unmodified Unity default scene.
- `Library/`, `Temp/`, `Logs/`, `UserSettings/`, and `obj/` are Unity-generated caches/artifacts — never edit or rely on their contents, and don't propose committing them.
- Every asset (`.cs`, `.unity`, `.asset`, folders, etc.) has a paired `.meta` file holding its GUID; when adding, renaming, or moving assets, keep the `.meta` file with it (Unity regenerates them for genuinely new files, but a mismatched/missing `.meta` for a moved file breaks references in scenes/prefabs).
