# Crystal Siege - Development Roadmap

## Phase 1: Core Gameplay (Current)
- [x] Game loop and update system
- [x] Enemy wave system
- [x] Tower placement and targeting
- [x] Resource management (gold)
- [x] Combat system (towers shooting enemies)
- [x] Basic UI (HUD with gold, wave, health)
- [ ] Sound effects and music

## Phase 2: Enhanced Mechanics
- [ ] Tower combination/fusion system
- [ ] Special tower abilities
- [ ] Power-ups and buffs
- [ ] Difficulty presets (Easy, Normal, Hard)
- [ ] Tutorial system
- [ ] Enemy variety (different enemy types)

## Phase 3: Polish & Features
- [ ] Main menu
- [ ] Pause menu
- [ ] Settings menu
- [ ] Leaderboard system
- [ ] Game statistics
- [ ] Animation system
- [ ] Visual effects (explosions, impacts)

## Phase 4: Advanced Features
- [ ] Endless wave mode
- [ ] Campaign mode with levels
- [ ] Boss waves
- [ ] Skill tree system
- [ ] Tower skins/cosmetics
- [ ] Challenge modes

## Phase 5: Optimization & Release
- [ ] Performance optimization
- [ ] Bug fixes and polish
- [ ] Platform optimization (Windows, Linux, Mac)
- [ ] Accessibility features
- [ ] Release preparation
- [ ] Community feedback integration

## Detailed Tasks

### Phase 1: Core Gameplay Completion

#### Audio System
```
Tasks:
- [ ] Create AudioManager class
- [ ] Load sound effects (tower placement, shooting, enemy death)
- [ ] Load background music
- [ ] Implement audio settings (volume control)
- [ ] Add UI sounds
```

**Files to Create:**
- `src/Managers/AudioManager.cs`
- Content files for audio assets

---

### Phase 2: Enhanced Mechanics

#### Tower Combination System
```
Tasks:
- [ ] Design combination rules
- [ ] Create CombinationManager
- [ ] Implement tower fusion logic
- [ ] Add visual feedback for combinations
- [ ] Test edge cases
```

#### Enemy Variety
```
Tasks:
- [ ] Create base Enemy class (already done)
- [ ] Extend with FastEnemy, TankEnemy, ShieldEnemy
- [ ] Add enemy-specific properties
- [ ] Implement special enemy behaviors
- [ ] Add difficulty curves per enemy type
```

#### Special Tower Abilities
```
Tasks:
- [ ] Design ability system
- [ ] Implement ability triggers
- [ ] Create cooldown system
- [ ] Add ability-specific effects
- [ ] Balance ability power levels
```

**Files to Create:**
- `src/Entities/Abilities/`
- `src/Managers/AbilityManager.cs`

---

### Phase 3: Polish & Features

#### Main Menu System
```
Tasks:
- [ ] Create MenuManager
- [ ] Design menu UI
- [ ] Implement menu navigation
- [ ] Add game options menu
- [ ] Create game over/win screens
```

#### Leaderboard System
```
Tasks:
- [ ] Create leaderboard data structure
- [ ] Implement file-based persistence
- [ ] Create LeaderboardManager
- [ ] Display top scores UI
- [ ] Allow score tracking
```

**Files to Create:**
- `src/Managers/MenuManager.cs`
- `src/Managers/LeaderboardManager.cs`
- `src/UI/`

---

### Phase 4: Advanced Features

#### Endless Wave Mode
```
Tasks:
- [ ] Modify WaveManager for endless waves
- [ ] Implement increasing difficulty scaling
- [ ] Add wave milestone rewards
- [ ] Create special challenge waves
```

#### Campaign Mode
```
Tasks:
- [ ] Design level progression
- [ ] Create level definitions
- [ ] Implement level objectives
- [ ] Add level-specific mechanics
```

**Files to Create:**
- `src/Managers/LevelManager.cs`
- `src/Utils/LevelData.cs`

---

### Phase 5: Optimization & Release

#### Performance Optimization
```
Tasks:
- [ ] Profile game performance
- [ ] Implement object pooling
- [ ] Add spatial partitioning
- [ ] Optimize rendering
- [ ] Test with large enemy counts
```

#### Platform Support
```
Tasks:
- [ ] Test on Linux
- [ ] Test on macOS
- [ ] Optimize for different resolutions
- [ ] Handle different input devices
```

---

## Implementation Priority

### High Priority (Next 2 Weeks)
1. Add audio system
2. Implement main menu
3. Pause functionality
4. Basic game polish

### Medium Priority (Next 4 Weeks)
1. Enemy variety
2. Tower abilities
3. Better graphics/animations
4. Leaderboard system

### Lower Priority (Future)
1. Campaign mode
2. Advanced mechanics
3. Optimization
4. Extra features

---

## Known Issues & TODOs

- [ ] Replace placeholder graphics with actual sprites
- [ ] Implement proper font rendering
- [ ] Add collision detection for tower placement (don't place on path)
- [ ] Implement tower sell function
- [ ] Add visual range indicators
- [ ] Better pathfinding visualization
- [ ] Add enemy waves preview
- [ ] Implement difficulty scaling per wave type

---

## Quick Start for New Features

### Adding a New Manager
```csharp
public class NewManager {
    public NewManager() { }
    
    public void Update(GameTime gameTime) { }
    public void Reset() { }
}

// Add to GameMain
private NewManager newManager;

// Initialize in constructor
newManager = new NewManager();

// Update in Update method
newManager.Update(gameTime);
```

### Adding a New Entity Type
```csharp
public class NewEntity {
    public Vector2 Position { get; set; }
    
    public void Update(GameTime gameTime) { }
    public void Draw(SpriteBatch spriteBatch) { }
}
```

### Adding a New Game State
1. Add to `GameState` enum in `GameStateManager.cs`
2. Handle state in `GameMain.Update()`
3. Add rendering logic in `GameMain.Draw()` if needed

---

## Resources for Development

### Adding Graphics
1. Create sprite images (PNG format)
2. Place in `Content/` folder
3. Load using MonoGame's ContentManager
4. Replace placeholder texture creation

### Adding Audio
1. Place audio files in `Content/` folder
2. Create AudioManager to load and play sounds
3. Reference in appropriate game events

### Creating UI
1. Design UI layout on paper/digital mockup
2. Create UI elements in `src/UI/`
3. Implement drawing and positioning
4. Add input handling for interactive elements

---

## Testing Checklist

Before each release:
- [ ] Game starts without errors
- [ ] All wave progression works
- [ ] Towers can be placed and upgraded
- [ ] Enemies spawn and move correctly
- [ ] Crystal takes damage properly
- [ ] Win/lose conditions trigger correctly
- [ ] Gold transactions are accurate
- [ ] Game performance is acceptable
- [ ] No memory leaks during extended play

---

## Contribution Guidelines

When adding new features:
1. Create a branch for the feature
2. Follow existing code style
3. Add comments for complex logic
4. Update relevant documentation
5. Test thoroughly before merging
6. Update this roadmap accordingly

---

## Questions & Support

For questions about implementation or architecture, refer to:
- `ARCHITECTURE.md` - System design and structure
- `GETTING_STARTED.md` - Project setup and running
- Code comments in relevant files

---

**Last Updated**: 2026-06-18
**Next Review**: When Phase 1 is fully complete
