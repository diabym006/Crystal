# Getting Started with Crystal Siege

Welcome to Crystal Siege! This guide will help you get started with developing and running the game.

## Prerequisites

- .NET 8.0 or higher
- Visual Studio Code (recommended) or Visual Studio 2022
- Git (for version control)

## Installation

### 1. Clone or Download the Project
```bash
cd Crystal
```

### 2. Restore Dependencies
```bash
dotnet restore
```

### 3. Build the Project
```bash
dotnet build
```

### 4. Run the Game
```bash
dotnet run
```

## Project Structure

```
src/
├── Core/
│   └── GameMain.cs           # Main game class and game loop
├── Entities/
│   ├── Tower.cs              # Tower implementation
│   ├── Enemy.cs              # Enemy implementation
│   ├── Crystal.cs            # Crystal implementation
│   └── Projectile.cs         # Projectile implementation
├── Managers/
│   ├── GameStateManager.cs   # Game state management
│   ├── ResourceManager.cs    # Gold/resources management
│   ├── WaveManager.cs        # Wave and enemy spawning
│   └── TowerManager.cs       # Tower management and combat
└── Utils/
    ├── Pathfinding.cs        # Pathfinding utilities
    └── TextureHelper.cs      # Texture creation helpers
```

## Game Controls

- **Keys 1-4**: Select tower type
  - 1: Basic Tower
  - 2: Sniper Tower
  - 3: Rapid Fire Tower
  - 4: Freeze Tower
- **Left Click**: Place selected tower
- **Right Click**: Upgrade selected tower
- **Space**: Start next wave
- **ESC**: Exit game

## How to Play

1. **Start the Game**: Run `dotnet run`
2. **Select a Tower**: Press 1-4 to select the tower type you want to place
3. **Place Towers**: Left-click on the game board to place towers
4. **Manage Resources**: Each tower costs gold. Defeat enemies to earn more gold
5. **Start Wave**: Press Space to start the enemy wave
6. **Survive**: Protect your crystal from enemies
7. **Upgrade**: Right-click on towers to upgrade them with your gold
8. **Progress**: Survive as many waves as possible!

## Developing the Game

### Adding New Features

#### 1. Add a New Tower Type
1. Add the tower type to the `TowerType` enum in `Tower.cs`
2. Add initialization logic in the `InitializeByType()` method
3. Add key binding in `HandleInput()` method in `GameMain.cs`

#### 2. Add New Game Mechanics
1. Create new entity classes in `src/Entities/`
2. Add logic in appropriate managers (`src/Managers/`)
3. Update the game loop in `GameMain.cs`

#### 3. Add Graphics and Animations
1. Place sprite files in the `Content/` folder
2. Use MonoGame's `Content` manager to load resources in `GameMain.LoadContent()`
3. Update drawing code in entity classes

### Project Commands

```bash
# Build the project
dotnet build

# Run the project
dotnet run

# Clean build artifacts
dotnet clean

# Format code
dotnet format
```

## Game Mechanics

### Wave System
- Each wave spawns multiple enemies
- Waves increase in difficulty (more enemies, stronger enemies)
- Complete wave objective: Defeat all enemies without the crystal being destroyed

### Resource Management
- **Gold**: Currency for purchasing and upgrading towers
- **Initial Gold**: 500
- **Enemy Gold Reward**: 50 + (wave * 10)
- **Tower Costs**: 100-200 depending on type

### Tower Types

1. **Basic Tower** (Cost: 100)
   - Balanced damage and fire rate
   - Medium range

2. **Sniper Tower** (Cost: 200)
   - High damage, slow fire rate
   - Long range

3. **Rapid Fire Tower** (Cost: 150)
   - Low damage, fast fire rate
   - Short range

4. **Freeze Tower** (Cost: 180)
   - Slows enemies
   - Medium damage

## Troubleshooting

### Build Errors
If you encounter build errors:
1. Clean the project: `dotnet clean`
2. Restore dependencies: `dotnet restore`
3. Rebuild: `dotnet build`

### Runtime Errors
- Check that .NET 8.0 is installed: `dotnet --version`
- Ensure all dependencies are installed: `dotnet restore`

### Performance Issues
- Disable fullscreen mode for better performance
- Reduce the number of active towers/enemies if experiencing lag

## Next Steps

1. **Customize Game Assets**: Add sprite graphics in the `Content/` folder
2. **Add Sound Effects**: Implement audio using MonoGame's audio API
3. **Expand Tower Types**: Add more unique tower abilities
4. **Implement Menus**: Create main menu and pause screen
5. **Add Difficulty Levels**: Implement different game difficulty settings
6. **Create Leaderboard**: Track high scores

## Resources

- [MonoGame Documentation](https://docs.monogame.net/)
- [MonoGame GitHub](https://github.com/MonoGame/MonoGame)
- [C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)

## License

This project is open source and available for personal and educational use.

## Support

For questions or issues, please check the project documentation or create an issue in the repository.
