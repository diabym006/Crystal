# Crystal Siege - Documentation Index

Welcome to the Crystal Siege project! This is your central hub for all documentation.

## 📖 Documentation Map

### Getting Started
- **[README.md](README.md)** - Project overview and features
- **[GETTING_STARTED.md](GETTING_STARTED.md)** - Setup instructions and gameplay guide
- **[SUMMARY.md](SUMMARY.md)** - Quick project overview

### Development
- **[ARCHITECTURE.md](ARCHITECTURE.md)** - System design and technical structure
- **[CONFIG.md](CONFIG.md)** - Configuration options and setup
- **[CONTRIBUTING.md](CONTRIBUTING.md)** - Contribution guidelines

### Project Management
- **[ROADMAP.md](ROADMAP.md)** - Development timeline and features
- **[CHANGELOG.md](CHANGELOG.md)** - Version history and changes
- **[INDEX.md](INDEX.md)** - This file

## 🎮 Game Guide

### Controls
| Action | Control |
|--------|---------|
| Select Tower 1 | Key `1` |
| Select Tower 2 | Key `2` |
| Select Tower 3 | Key `3` |
| Select Tower 4 | Key `4` |
| Place Tower | Left Click |
| Upgrade Tower | Right Click |
| Start Wave | Space |
| Exit Game | ESC |

### Towers

1. **Basic Tower** - Cost: 100 gold
   - Balanced attack and range
   - Good all-purpose choice

2. **Sniper Tower** - Cost: 200 gold
   - Long range, high damage
   - Slow fire rate

3. **Rapid Fire Tower** - Cost: 150 gold
   - Fast shooting
   - Lower damage per shot

4. **Freeze Tower** - Cost: 180 gold
   - Slows enemies
   - Medium damage

### Game Objective
- Protect the crystal at the end of the path
- Survive 10 waves of enemies
- Manage gold wisely to build and upgrade towers

## 📁 Project Structure

```
Crystal/
├── src/
│   ├── Core/              Main game class
│   ├── Entities/          Game objects (Tower, Enemy, etc.)
│   ├── Managers/          State management systems
│   └── Utils/             Helper utilities
├── Content/               Game assets (sprites, sounds)
├── bin/                   Compiled output
├── .vscode/               VS Code configuration
├── .github/               GitHub configuration
└── Documentation/         All markdown docs
```

## 🚀 Quick Start

```bash
# 1. Navigate to project
cd Crystal

# 2. Build
dotnet build

# 3. Run
dotnet run

# 4. Play the game!
```

## 💻 Development Commands

```bash
# Build the project
dotnet build

# Run the project
dotnet run

# Watch mode (auto-rebuild and run)
dotnet watch run

# Clean build artifacts
dotnet clean

# Restore dependencies
dotnet restore

# Format code
dotnet format
```

## 📚 Core Concepts

### Managers
- **GameStateManager** - Manages game states (playing, paused, game over)
- **ResourceManager** - Handles gold and economy
- **WaveManager** - Controls enemy spawning and waves
- **TowerManager** - Manages towers and combat

### Entities
- **Tower** - Defensive structure (4 types available)
- **Enemy** - Attacking units that follow a path
- **Crystal** - Objective to protect
- **Projectile** - Ammunition fired by towers

### Systems
- Pathfinding - Enemy movement along path
- Targeting - Towers finding and attacking enemies
- Collision - Projectile hitting detection
- Events - Decoupled system communication

## 🎯 Common Tasks

### I want to...

#### Play the game
→ See [GETTING_STARTED.md](GETTING_STARTED.md)

#### Understand the code
→ Read [ARCHITECTURE.md](ARCHITECTURE.md)

#### Add a new feature
→ Check [ROADMAP.md](ROADMAP.md) then [CONTRIBUTING.md](CONTRIBUTING.md)

#### Configure the game
→ Review [CONFIG.md](CONFIG.md)

#### Set up development environment
→ Follow [GETTING_STARTED.md](GETTING_STARTED.md) "Development" section

#### Deploy/release
→ See [CHANGELOG.md](CHANGELOG.md) "How to Release" section

#### Debug an issue
→ Use VS Code debugger (F5) or check troubleshooting guides

## 📊 Project Statistics

- **Language**: C#
- **Framework**: MonoGame 3.8.1
- **Target**: .NET 8.0
- **Platform**: Windows, Linux, macOS
- **Classes**: 15+
- **Lines of Code**: ~2,500+
- **Documentation**: 10+ files

## 🔧 Development Tools

### Required
- .NET 8.0 SDK
- Git
- Text editor (VS Code recommended)

### Optional
- Visual Studio 2022
- MonoGame Studio
- Performance profiler

## 📖 Learning Resources

### MonoGame
- [Official Documentation](https://docs.monogame.net/)
- [GitHub Repository](https://github.com/MonoGame/MonoGame)
- [Community Forum](https://community.monogame.net/)

### C#
- [Microsoft Docs](https://docs.microsoft.com/dotnet/csharp/)
- [C# Tutorial](https://www.w3schools.com/cs/)

### Game Development
- [Game Design Document](N/A - Planned)
- [Tower Defense Mechanics](https://en.wikipedia.org/wiki/Tower_defense)

## 🤝 Contributing

1. Read [CONTRIBUTING.md](CONTRIBUTING.md)
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 🐛 Reporting Issues

When reporting issues, include:
- Clear title
- Steps to reproduce
- Expected vs actual behavior
- System information
- Screenshots if applicable

## ✅ Checklist for New Developers

- [ ] Read README.md
- [ ] Follow GETTING_STARTED.md setup
- [ ] Build the project successfully
- [ ] Run the game
- [ ] Read ARCHITECTURE.md
- [ ] Explore the source code
- [ ] Try making a simple modification
- [ ] Join development discussions

## 🎓 Architecture Overview

```
User Input → GameMain.HandleInput()
    ↓
Managers Process Input
    ↓
Entities Update (Towers, Enemies, etc.)
    ↓
Events Fire (if needed)
    ↓
Render All Entities
    ↓
Display Output
```

## 📱 Version Information

- **Current**: 0.0.1 (Development)
- **Status**: 🟡 Beta (Core features working)
- **Last Updated**: 2026-06-18

## 🗺️ Roadmap Overview

- **Phase 1** (Current): Core gameplay ✅
- **Phase 2**: Audio and enhanced mechanics
- **Phase 3**: Polish and UI
- **Phase 4**: Advanced features
- **Phase 5**: Optimization and release

See [ROADMAP.md](ROADMAP.md) for detailed timeline.

## 💬 Getting Help

### For Setup Issues
→ [GETTING_STARTED.md](GETTING_STARTED.md)

### For Code Questions
→ [ARCHITECTURE.md](ARCHITECTURE.md)

### For Contributing
→ [CONTRIBUTING.md](CONTRIBUTING.md)

### For Configuration
→ [CONFIG.md](CONFIG.md)

### For Bugs/Features
→ GitHub Issues

## 🎉 Quick Links

| Resource | Purpose |
|----------|---------|
| [README.md](README.md) | What is Crystal Siege? |
| [GETTING_STARTED.md](GETTING_STARTED.md) | How to run? |
| [ARCHITECTURE.md](ARCHITECTURE.md) | How does it work? |
| [ROADMAP.md](ROADMAP.md) | What's planned? |
| [CONTRIBUTING.md](CONTRIBUTING.md) | How to contribute? |
| [CONFIG.md](CONFIG.md) | How to configure? |
| [CHANGELOG.md](CHANGELOG.md) | What changed? |
| [SUMMARY.md](SUMMARY.md) | Quick overview? |

## 🔍 Search by Topic

### Game Mechanics
- Tower types → [README.md](README.md)
- Enemy system → [ARCHITECTURE.md](ARCHITECTURE.md)
- Wave system → [ROADMAP.md](ROADMAP.md)

### Development
- Project setup → [GETTING_STARTED.md](GETTING_STARTED.md)
- Code structure → [ARCHITECTURE.md](ARCHITECTURE.md)
- Adding features → [CONTRIBUTING.md](CONTRIBUTING.md)

### Configuration
- Game settings → [CONFIG.md](CONFIG.md)
- Build options → [CONFIG.md](CONFIG.md)
- IDE setup → [GETTING_STARTED.md](GETTING_STARTED.md)

## 📝 File Descriptions

| File | Type | Size | Purpose |
|------|------|------|---------|
| README.md | Markdown | Long | Main project info |
| GETTING_STARTED.md | Markdown | Long | Setup guide |
| ARCHITECTURE.md | Markdown | Very Long | Technical deep dive |
| CONFIG.md | Markdown | Long | Configuration guide |
| ROADMAP.md | Markdown | Long | Development plan |
| CONTRIBUTING.md | Markdown | Long | Contribution guide |
| CHANGELOG.md | Markdown | Medium | Version history |
| SUMMARY.md | Markdown | Medium | Quick overview |
| INDEX.md | Markdown | Medium | This file |

---

## Need Help?

1. **Can't find what you're looking for?** Use Ctrl+F to search this page
2. **Have a question?** Check [GETTING_STARTED.md](GETTING_STARTED.md) FAQ section
3. **Found a bug?** Create an issue on GitHub
4. **Want to contribute?** Read [CONTRIBUTING.md](CONTRIBUTING.md)

## Quick Navigation

- **Newcomer?** Start with [README.md](README.md)
- **Developer?** Go to [ARCHITECTURE.md](ARCHITECTURE.md)
- **Setup issues?** Check [GETTING_STARTED.md](GETTING_STARTED.md)
- **Want to code?** Read [CONTRIBUTING.md](CONTRIBUTING.md)
- **Lost?** You're reading it! 😊

---

**Welcome to Crystal Siege!** 🎮

For the latest updates, visit [CHANGELOG.md](CHANGELOG.md).

Last updated: 2026-06-18
