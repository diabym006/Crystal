# Crystal Siege - Architecture Documentation

## Project Overview

Crystal Siege is a 2D Tower Defense game built with C# and MonoGame. The project follows a modular, manager-based architecture to handle game logic, entity management, and state management.

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                      GameMain (Main Game Loop)              │
│                    (MonoGame Game class)                     │
└──────────────────────────────┬──────────────────────────────┘
         │
         ├─────────────────────────────────────────────────────┐
         │                                                     │
    ┌────▼─────────┐  ┌──────────────────┐  ┌───────────────┐│
    │   Managers   │  │    Entities      │  │   Utils       ││
    ├──────────────┤  ├──────────────────┤  ├───────────────┤│
    │GameStateMgr  │  │ Tower            │  │Pathfinding    ││
    │ResourceMgr   │  │ Enemy            │  │TextureHelper  ││
    │WaveMgr       │  │ Crystal          │  │               ││
    │TowerMgr      │  │ Projectile       │  │               ││
    └──────────────┘  └──────────────────┘  └───────────────┘│
         │                    │                    │           │
         └────────────────────┴────────────────────┘───────────┘
                              │
                   ┌──────────▼──────────┐
                   │  MonoGame Framework │
                   │  (Graphics, Input,  │
                   │   Audio, etc.)      │
                   └─────────────────────┘
```

## Core Components

### 1. **GameMain** (`src/Core/GameMain.cs`)
The main game class that extends MonoGame's `Game` class. Responsibilities:
- Game initialization and setup
- Main game loop (Update/Draw)
- Input handling
- Coordinate between managers and entities
- Rendering

Key Methods:
- `Initialize()` - Set up graphics and window
- `LoadContent()` - Load/initialize resources
- `Update(GameTime)` - Update game logic
- `Draw(GameTime)` - Render game elements
- `HandleInput()` - Process user input

### 2. **Managers** (`src/Managers/`)

#### GameStateManager
Manages the overall game state and flow:
- Current game state (Playing, Paused, GameOver, Victory)
- Score tracking
- Win/lose conditions
- State change events

#### ResourceManager
Manages player resources (gold):
- Gold balance tracking
- Adding/removing gold
- Affordability checks
- Gold change events

#### WaveManager
Manages enemy waves:
- Wave spawning and progression
- Enemy generation
- Wave completion detection
- Difficulty scaling

#### TowerManager
Manages towers and projectiles:
- Tower placement and upgrades
- Targeting and combat
- Projectile management
- Tower-enemy collision detection

### 3. **Entities** (`src/Entities/`)

#### Tower
Represents a defensive tower:
- Position, range, damage, fire rate
- Tower types (Basic, Sniper, Rapid, Freeze)
- Upgrade system
- Firing mechanics

#### Enemy
Represents an enemy unit:
- Pathfinding along defined route
- Health and damage system
- Slow/debuff effects
- Wave-based difficulty scaling

#### Crystal
Represents the objective to protect:
- Health points
- Victory/loss condition trigger
- Visual representation with health bar

#### Projectile
Represents bullets fired by towers:
- Projectile types (Normal, Slow, Heavy)
- Collision detection with enemies
- Damage application
- Special effects (slow/freeze)

### 4. **Utilities** (`src/Utils/`)

#### Pathfinding
Path generation and manipulation:
- `CreateSimplePath()` - Create basic enemy path
- `CreateWindingPath()` - Create complex enemy path
- `GetClosestPointOnPath()` - Find nearest point on path

#### TextureHelper
Dynamic texture creation:
- `CreateColorTexture()` - Create colored rectangles
- `CreatePixelTexture()` - Create 1x1 pixel textures
- Texture caching (for performance)

## Game Flow

```
┌─────────────────────┐
│   Game Initialized  │
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐
│  Load Content       │
│ (Resources, Fonts)  │
└──────────┬──────────┘
           │
           ▼
┌─────────────────────┐     ┌──────────────────────┐
│ Start Wave          │────▶│ Wait for Player      │
└──────────┬──────────┘     │ (Place Towers)       │
           │                └──────────────────────┘
           ▼
┌─────────────────────────────────────────┐
│  Game Loop (Update/Draw)                │
├─────────────────────────────────────────┤
│ • Update Enemy Positions                │
│ • Tower Targeting & Firing              │
│ • Projectile Movement & Collision       │
│ • Enemy Spawning                        │
│ • Resource Updates                      │
│ • Render All Entities                   │
└──────────┬──────────────────────────────┘
           │
           ├─────────────────────────────┐
           │                             │
           ▼                             ▼
┌──────────────────────┐    ┌────────────────────┐
│  All Enemies Dead?   │    │ Crystal Destroyed? │
│  More Waves?         │    │                    │
│  Next Wave           │    │ Game Over          │
└──────────┬───────────┘    └────────────────────┘
           │
           ├─────────────────────────────┐
           │                             │
         YES                            NO
           │                             │
           ▼                             ▼
    (Continue...)            (Check Win Condition)
```

## Data Flow

### Tower Placement
```
User Input → HandleInput() → TowerManager.PlaceTower()
   ↓
ResourceManager (Check Gold) → Tower Created
   ↓
ResourceManager (Deduct Gold) → Tower Added to List
```

### Enemy Spawning
```
WaveManager.Update() → Time to Spawn?
   ↓
Create New Enemy → Add to Active Enemies List
   ↓
Set Start Position on Path
```

### Combat System
```
Tower.Update() → Find Target (Closest Enemy)
   ↓
Tower.CanShoot() → Fire Rate Check
   ↓
Create Projectile → Add to Projectiles List
   ↓
Projectile.Update() → Check Collision with Enemies
   ↓
Hit Detected → Projectile.Explode() → Enemy.TakeDamage()
```

## Event System

The game uses C# events for decoupled communication:

```csharp
// Resource changes
ResourceManager.OnGoldChanged += (gold) => UpdateUI();

// Tower events
TowerManager.OnTowerPlaced += (tower) => PlayPlaceSound();
TowerManager.OnTowerUpgraded += (tower) => PlayUpgradeSound();

// Wave events
WaveManager.OnWaveStarted += () => ResetWaveUI();
WaveManager.OnWaveCompleted += () => PrepareNextWave();
WaveManager.OnEnemySpawned += (enemy) => TrackEnemy();

// Game state events
GameStateManager.OnStateChanged += (state) => HandleStateChange(state);
GameStateManager.OnGameOver += () => ShowGameOverScreen();
GameStateManager.OnGameWon += () => ShowWinScreen();
```

## Performance Considerations

1. **Object Pooling**: Projectiles and enemies can be pooled to reduce garbage collection
2. **Spatial Partitioning**: Tower targeting could use quad-trees for large numbers of enemies
3. **Texture Caching**: Textures are created once and reused
4. **Event Optimization**: Unsubscribe from events when they're no longer needed

## Extensibility Points

### Adding New Features

1. **New Tower Type**:
   - Add to `TowerType` enum
   - Add initialization in `Tower.InitializeByType()`
   - Add key binding in `GameMain.HandleInput()`

2. **New Enemy Type**:
   - Extend or create new enemy class
   - Add to `WaveManager.SpawnEnemy()`
   - Adjust difficulty scaling

3. **New Game Mechanic**:
   - Create manager or utility class
   - Integrate with game loop in `GameMain`
   - Add UI representation

4. **New Event**:
   - Add `event Action` property to relevant class
   - Invoke event at appropriate time
   - Subscribe in other systems as needed

## Directory Structure

```
CrystalSiege/
├── src/
│   ├── Core/
│   │   └── GameMain.cs              # Main game class
│   ├── Entities/
│   │   ├── Tower.cs                 # Tower entity
│   │   ├── Enemy.cs                 # Enemy entity
│   │   ├── Crystal.cs               # Crystal entity
│   │   └── Projectile.cs            # Projectile entity
│   ├── Managers/
│   │   ├── GameStateManager.cs      # Game state management
│   │   ├── ResourceManager.cs       # Resource management
│   │   ├── WaveManager.cs           # Wave management
│   │   └── TowerManager.cs          # Tower management
│   └── Utils/
│       ├── Pathfinding.cs           # Pathfinding utilities
│       └── TextureHelper.cs         # Texture utilities
├── Content/
│   └── Content.mgcb                 # MonoGame content build
├── Program.cs                       # Entry point
├── CrystalSiege.csproj              # Project file
└── README.md                        # Project documentation
```

## Future Architectural Improvements

1. **Entity Component System (ECS)**: Refactor to use ECS for better flexibility
2. **Service Locator**: Implement dependency injection for better testability
3. **Command Pattern**: Use commands for better input handling and replays
4. **State Machine**: Implement proper state machine for game states
5. **Audio System**: Create dedicated audio manager
6. **Input Abstraction**: Create abstraction layer for input handling

## Testing

Key systems to test:
- Resource manager (gold transactions)
- Tower targeting and damage calculation
- Pathfinding algorithms
- Game state transitions
- Wave difficulty scaling

## Conclusion

Crystal Siege uses a manager-based architecture that separates concerns and allows for easy extension. The main game loop coordinates between managers that handle specific aspects of the game. This design pattern makes the codebase maintainable, scalable, and easy to understand.
