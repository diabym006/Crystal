# Crystal Siege

A 2D Top-Down Tower Defense game built with C# and MonoGame.

## About the Game

**Crystal Siege** is a strategic tower defense game where you must protect a central crystal from waves of monsters by placing and upgrading towers along an enemy path.

### Key Features
- **Tower Defense Gameplay:** Place towers strategically to stop enemies
- **Wave System:** Face progressively challenging waves of monsters
- **Resource Management:** Earn and spend gold wisely to upgrade towers
- **Strategic Depth:** Different tower types with unique abilities
- **Increasing Difficulty:** Each wave brings new challenges

### Game Objectives
1. Survive as many enemy waves as possible
2. Protect the crystal from being destroyed
3. Manage limited gold resources efficiently
4. Upgrade towers to handle stronger enemies

## Installation

### Requirements
- .NET 6.0 or higher
- Windows, macOS, or Linux

### Setup
```bash
# Clone or download the project
cd Crystal

# Build the project
dotnet build

# Run the game
dotnet run
```

## Game Controls

- **Left Click:** Place tower (when in placement mode)
- **Right Click:** Select tower for upgrade
- **Space:** Start next wave
- **ESC:** Pause menu
- **Numbers (1-9):** Select tower type to place

## Project Structure

```
src/
├── Core/              # Game logic
│   ├── GameState.cs
│   └── GameLoop.cs
├── Entities/          # Game objects
│   ├── Tower.cs
│   ├── Enemy.cs
│   ├── Crystal.cs
│   └── Projectile.cs
├── Managers/          # Game management
│   ├── WaveManager.cs
│   ├── ResourceManager.cs
│   ├── TowerManager.cs
│   └── EventManager.cs
├── UI/                # User interface
│   ├── UIManager.cs
│   └── HUD.cs
└── Utils/             # Utilities
    ├── Pathfinding.cs
    └── Helpers.cs
```

## Game Systems

### Wave System
Enemies spawn in waves with increasing difficulty. Each wave:
- Introduces more enemies
- Increases enemy health and speed
- Provides more gold rewards

### Resource Management
- **Gold:** Earn from defeating enemies, spend on towers and upgrades
- **Build Points:** Available on the path for tower placement

### Tower Types
- **Basic Tower:** Balanced attack and range
- **Sniper Tower:** Long range, high damage, slow fire rate
- **Rapid Tower:** Fast fire rate, lower damage
- **Freeze Tower:** Slows enemies

## Development

### Adding New Features
1. Create entity classes in `src/Entities/`
2. Add game logic in `src/Core/`
3. Create managers in `src/Managers/`
4. Update UI in `src/UI/`

### Building with Custom Assets
Place game assets (images, sounds) in the `Content/` folder and reference them in your code.

## Future Enhancements
- [ ] Special tower abilities
- [ ] Tower combination/fusion system
- [ ] Leaderboard system
- [ ] Difficulty presets
- [ ] Boss waves
- [ ] Power-ups and modifiers

## License
This project is open source and available for personal and educational use.

## Credits
Built with C# and MonoGame framework.
