# Crystal Siege - Project Instructions

Crystal Siege is a 2D Top-Down Tower Defense Game built with C# and MonoGame.

## Game Overview
- **Genre:** Tower Defense 2D
- **Objective:** Protect a central crystal from successive waves of monsters
- **Core Mechanics:** 
  - Place and upgrade towers along a path
  - Manage resources (gold)
  - Survive as many waves as possible
  - Strategic tower placement and resource management

## Project Structure
```
CrystalSiege/
├── src/
│   ├── Core/              # Game logic and managers
│   ├── Entities/          # Game objects (towers, enemies, crystal)
│   ├── Managers/          # Game state management
│   ├── UI/                # User interface
│   └── Utils/             # Helper functions and utilities
├── Content/               # Game assets (sprites, sounds)
└── CrystalSiege.csproj   # Project file
```

## Build Instructions
```bash
dotnet build
```

## Run Instructions
```bash
dotnet run
```

## Development
- **Framework:** MonoGame 3.8.1.294
- **Target Framework:** .NET 6.0
- **Language:** C#

## Project Status
- [x] Core game loop implemented
- [x] Enemy wave system
- [x] Tower placement system
- [x] Tower upgrade system
- [x] Resource management
- [x] Basic UI implementation
- [ ] Audio system
- [ ] Advanced graphics
- [ ] Main menu system
