# Crystal Siege - Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Initial project structure
- Core game loop
- Entity system (Towers, Enemies, Crystal, Projectiles)
- Game managers (State, Resources, Waves, Towers)
- Pathfinding system
- Tower placement and upgrade system
- Enemy spawning and wave management
- Resource management (gold)
- Basic UI (HUD)
- Texture generation utilities
- Documentation:
  - README.md
  - GETTING_STARTED.md
  - ARCHITECTURE.md
  - ROADMAP.md
  - CONTRIBUTING.md
  - CONFIG.md

### Features

#### Game Mechanics
- Tower Defense gameplay with 4 tower types:
  - Basic Tower (balanced)
  - Sniper Tower (long range, high damage)
  - Rapid Fire Tower (fast shooting)
  - Freeze Tower (slow enemies)
- Enemy wave system with difficulty scaling
- Crystal protection objective
- Gold-based economy
- Tower upgrade system

#### Systems Implemented
- Game State Management
- Resource Management
- Wave Spawning System
- Tower Targeting & Combat
- Enemy Movement & Health
- Projectile System
- Event System

#### User Interface
- HUD Display (Gold, Wave, Crystal Health)
- Tower selection interface
- Game over/victory screens
- Controls help text

### Known Issues
- Placeholder graphics (colored rectangles)
- No sound effects or music
- Limited UI polish
- No main menu system
- No pause functionality

### TODO / Future Enhancements
- Sound system implementation
- Graphics and animations
- Main menu
- Pause functionality
- Leaderboard system
- Enemy variety
- Special tower abilities
- Campaign mode
- Endless wave mode

## [0.0.1] - 2026-06-18

### Initial Release
- Project scaffolding
- Basic game loop
- Core entity system
- Manager architecture
- Documentation

---

## Version Numbering

Versions follow semantic versioning:
- **MAJOR**: Breaking changes or major new features
- **MINOR**: New features in a backwards-compatible manner
- **PATCH**: Backwards-compatible bug fixes

### Release Candidate Versions
- Use `-rc` suffix: `1.0.0-rc1`

### Development Versions
- Use `-dev` suffix: `1.1.0-dev`

---

## How to Release

1. Update version in `CrystalSiege.csproj`:
   ```xml
   <Version>1.0.0</Version>
   ```

2. Update this CHANGELOG.md with changes

3. Create a commit:
   ```bash
   git add CHANGELOG.md CrystalSiege.csproj
   git commit -m "chore: Release v1.0.0"
   ```

4. Create a tag:
   ```bash
   git tag -a v1.0.0 -m "Release version 1.0.0"
   git push origin v1.0.0
   ```

5. Create a GitHub release with the changelog

---

## Changelog Entry Format

When adding entries, use this format:

```markdown
### Added
- New feature description

### Changed
- Modified behavior description

### Fixed
- Bug fix description

### Deprecated
- Feature to be removed description

### Removed
- Feature removal description

### Security
- Security fix description
```

---

## Categories

- **Added**: For new features
- **Changed**: For changes in existing functionality
- **Fixed**: For any bug fixes
- **Deprecated**: For soon-to-be removed features
- **Removed**: For now removed features
- **Security**: In case of vulnerabilities

---

## Unreleased Features in Progress

### Phase 2 (In Development)
- [ ] Audio system implementation
- [ ] Enemy variety (different enemy types)
- [ ] Special tower abilities
- [ ] Tower combination system

### Phase 3 (Planned)
- [ ] Main menu system
- [ ] Pause functionality
- [ ] Settings menu
- [ ] Leaderboard system

### Phase 4 (Future)
- [ ] Campaign mode
- [ ] Endless wave mode
- [ ] Boss waves
- [ ] Skill tree system

---

## Deprecation Notices

### Deprecated Features
(None at this time)

### Upcoming Breaking Changes
(None planned for v1.0.0)

---

## Migration Guides

### From Early Development to v1.0.0
(No migration needed - first stable version)

---

## Performance Notes

### Optimization History
- [Unreleased]: Initial implementation
  - Basic texture generation
  - Simple collision detection
  - No optimization yet

### Known Performance Issues
- Large number of enemies (100+) may cause slowdown
- No object pooling implemented
- Texture generation in draw calls (not optimized)

---

## Compatibility

### Supported Platforms
- Windows 10/11 (.NET 8.0+)
- Linux (.NET 8.0+)
- macOS (.NET 8.0+)

### Minimum Requirements
- .NET 8.0 Runtime
- MonoGame 3.8.1 (via NuGet)
- 50MB disk space
- Basic graphics support (OpenGL 3.0+)

### Known Incompatibilities
- .NET 6.0 (requires .NET 8.0)
- Windows 7/8 (requires Windows 10+)

---

## External Dependencies

### Direct Dependencies
- MonoGame.Framework.DesktopGL (3.8.1.303)

### Development Dependencies
- .NET SDK 8.0+
- MonoGame Content Builder (optional)

### Runtime Dependencies
- OpenGL (for graphics rendering)

---

## Support & Help

For issues or questions:
1. Check [GETTING_STARTED.md](GETTING_STARTED.md)
2. Review [ARCHITECTURE.md](ARCHITECTURE.md)
3. Search existing issues on GitHub
4. Create a new issue with details

---

## Attribution

Contributors and their contributions are listed in CONTRIBUTORS.md

---

## License

All changes are licensed under the same license as the project.

---

**Last Updated**: 2026-06-18
**Maintained By**: Crystal Siege Development Team
