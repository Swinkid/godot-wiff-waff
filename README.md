# Pong

A simple Pong clone built with Godot and C#.

## Project Structure

- `main.tscn` - Main scene for the game.
- `Ball.cs` / `Ball.tscn` - Ball logic and ball scene.
- `Paddle.cs` / `paddle.tscn` - Paddle logic and paddle scene.
- `Hud.cs` / `Hud.tscn` - HUD and score display.
- `Score.cs` / `Score.tscn` - Score label behavior.
- `walls.tscn` - Wall collision scene.
- `art/` - Game art assets.
- `fonts/` - Font assets.
- `notes.txt` - Asset source reference.
- `pong.csproj` / `pong.sln` - C# project and solution files.
- `project.godot` - Godot project configuration.

## Requirements

- Godot Engine 4.x
- .NET 7 SDK (or compatible .NET version used by the project)

## Setup and Run

1. Open the project folder in Godot.
2. Make sure the C# environment is configured in Godot.
3. Open `main.tscn` and run the scene.

## Controls

- Player One: `W` / `S` (or configured input actions for paddle one)
- Player Two: `Up` / `Down` (or configured input actions for paddle two)

## Notes

- The project uses C# scripts for game logic.
- Score updates are handled through HUD and score label nodes.
- The ball resets to the center when it exits the play area.
- 
## License

This project is provided as-is for learning and experimentation.
