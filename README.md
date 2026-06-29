# Soem

A small 2D Unity game inspired by Flappy Bird. Instead of a bird, the player controls Child Luffy, flapping upward with input, avoiding moving pipe obstacles, earning score by passing through pipe gaps, and restarting after game over.

## Project Overview

- **Engine:** Unity `2022.3.62f3`
- **Render pipeline:** Universal Render Pipeline, 2D Renderer
- **Main scene:** `Assets/Scenes/SampleScene.unity`
- **Input:** Spacebar or left mouse click
- **Player:** Child Luffy
- **Goal:** Survive as long as possible and pass pipes to increase the score

## Gameplay

Child Luffy is controlled by a `Rigidbody2D`. Pressing Space or clicking makes him flap upward. Pipes spawn at intervals and move left across the screen. Passing through the middle trigger adds score. Colliding with a pipe or another hazard ends the run, stops pipe movement/spawning, and shows the game-over UI.

## Controls

| Action | Input |
| --- | --- |
| Flap / jump | `Space` |
| Flap / jump | Left mouse click |
| Restart | Game-over restart button |

## Project Structure

```text
Assets/
  GameManager.cs                  Main score, game-over, and restart manager
  luffyscript.cs                  PlayerController and older helper classes
  logicscript.cs                  Score and restart UI logic
  pipescript.cs                   Pipe movement and cleanup
  pipespawnscript.cs              Pipe spawning and stop logic
  pipemiddletrigger.cs            Score trigger between pipe pairs
  pipe.prefab                     Pipe obstacle prefab
  image-removebg-preview.png      Child Luffy player image asset
  unitytut-pipe.png               Pipe sprite asset
  Scenes/
    SampleScene.unity             Main playable scene
  Settings/
    UniversalRP.asset             URP settings
    Renderer2D.asset              2D renderer settings
Packages/
  manifest.json                   Unity package dependencies
  packages-lock.json              Locked package versions
ProjectSettings/
  ProjectVersion.txt              Required Unity editor version
  *.asset                         Unity project settings
```

## Requirements

- Unity Hub
- Unity Editor `2022.3.62f3` or another compatible Unity `2022.3 LTS` version
- Git, if you want to version the project on GitHub

## How To Run

1. Open Unity Hub.
2. Select **Add project from disk**.
3. Choose this project folder.
4. Open it with Unity `2022.3.62f3`.
5. Open `Assets/Scenes/SampleScene.unity`.
6. Press **Play**.

Unity will regenerate local cache folders such as `Library/`, `Temp/`, `Logs/`, and `obj/` when the project is opened.

## Scripts

### `PlayerController`

Handles player input, flap force, animation trigger, flap sound, and death detection.

### `GameManager`

Tracks score, updates score UI, shows the game-over panel, stops active pipes, stops spawning, and reloads the scene on restart.

### `PipeSpawnScript`

Spawns pipe prefabs at random vertical positions on a timer.

### `pipescript`

Moves pipe objects left every frame and destroys them after they move off-screen.

### `PipeMiddleScript`

Detects when the player passes through the score trigger and increases the score.

### `LogicScript`

Older UI scoring/restart helper used by parts of the current scene.

## GitHub Upload Guide

Push the real project files only. Do **not** push Unity-generated cache, build output, or local editor settings.

### Push These

- `Assets/`
- `Packages/manifest.json`
- `Packages/packages-lock.json`
- `ProjectSettings/`
- `.gitignore`
- `README.md`

### Usually Push These Too

- `.vsconfig`, if you want Visual Studio users to get the same recommended components
- `*.sln` and `*.csproj` are optional for Unity projects. This repo's `.gitignore` ignores them because Unity can regenerate them. If you prefer to keep `soem.sln`, remove `*.sln` from `.gitignore` first.

### Do Not Push These

- `Library/`
- `Temp/`
- `Logs/`
- `obj/`
- `.vs/`
- `Build/`
- `Builds/`
- `UserSettings/`
- Generated cache files
- Personal IDE/editor files

## Recommended First Git Commit

```bash
git init
git add .gitignore README.md Assets Packages ProjectSettings .vsconfig
git commit -m "Initial Unity project"
```

If you decide to include the solution file too, first remove `*.sln` from `.gitignore`, then run:

```bash
git add soem.sln
git commit -m "Add Unity solution file"
```

## Notes

- Keep `.meta` files with their matching Unity assets. Unity uses them to preserve asset references.
- Avoid renaming or deleting `.meta` files manually.
- Before pushing, open the project once in Unity and confirm the scene plays correctly.
- If asset files are very large in the future, consider Git LFS.
