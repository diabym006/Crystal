# Contributing to Crystal Siege

Thank you for your interest in contributing to Crystal Siege! This document provides guidelines and instructions for contributing to the project.

## Code of Conduct

- Be respectful and inclusive
- Provide constructive feedback
- Focus on the code, not the person
- Help others learn and grow

## Getting Started

1. Fork the repository
2. Clone your fork
3. Create a feature branch: `git checkout -b feature/your-feature-name`
4. Make your changes
5. Test thoroughly
6. Commit with clear messages
7. Push to your fork
8. Create a Pull Request

## Development Setup

```bash
# Clone the repository
git clone https://github.com/yourusername/crystal-siege.git
cd crystal-siege

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the project
dotnet run
```

## Project Structure

```
src/
├── Core/              # Main game logic
├── Entities/          # Game objects
├── Managers/          # State and system management
└── Utils/             # Helper utilities
```

## Coding Standards

### Naming Conventions
- Classes: `PascalCase` (e.g., `TowerManager`)
- Methods: `PascalCase` (e.g., `PlaceTower`)
- Properties: `PascalCase` (e.g., `Position`)
- Private fields: `_camelCase` or `camelCase`
- Local variables: `camelCase` (e.g., `towerCost`)
- Constants: `UPPER_SNAKE_CASE`

### Code Style
```csharp
// Good: Clear, readable, well-documented
public void PlaceTower(Vector2 position, TowerType type)
{
    // Validate input
    if (position.X < 0 || position.Y < 0)
        return;
    
    // Create and add tower
    var tower = new Tower(position, type);
    towers.Add(tower);
}

// Avoid: Unclear, poorly documented
public void pt(Vector2 p, TowerType t)
{
    var tw = new Tower(p, t);
    towers.Add(tw);
}
```

### Comments & Documentation
```csharp
/// <summary>
/// Places a new tower at the specified position.
/// </summary>
/// <param name="position">The world position for the tower</param>
/// <param name="type">The type of tower to place</param>
/// <returns>True if tower was placed successfully</returns>
public bool PlaceTower(Vector2 position, TowerType type)
{
    // Validate position
    if (!IsValidPlacement(position))
        return false;
    
    // Create tower...
}
```

## Adding New Features

### Feature Branch Naming
- `feature/audio-system`
- `feature/new-tower-type`
- `bugfix/projectile-collision`
- `docs/architecture-guide`

### Commit Messages
```
Good commit messages:
- feat: Add freeze tower ability
- fix: Correct enemy pathfinding calculation
- refactor: Improve tower targeting algorithm
- docs: Update architecture documentation
- test: Add unit tests for ResourceManager

Format:
[type]: [short description]
[blank line]
[optional detailed explanation]
```

## Testing

### Manual Testing Checklist
- [ ] Feature works as intended
- [ ] No regressions in existing features
- [ ] UI updates correctly
- [ ] Performance acceptable
- [ ] Edge cases handled

### Writing Tests
```csharp
// Example: Testing ResourceManager
public class ResourceManagerTests
{
    [Test]
    public void AddGold_IncreasesBalance()
    {
        var manager = new ResourceManager(100);
        manager.AddGold(50);
        
        Assert.AreEqual(150, manager.Gold);
    }
}
```

## Pull Request Process

1. **Update Documentation**
   - Update README.md if needed
   - Add to ROADMAP.md
   - Update ARCHITECTURE.md if structure changes

2. **Write Clear PR Description**
   ```
   ## Description
   [Brief description of changes]
   
   ## Type of Change
   - [ ] Bug fix
   - [ ] New feature
   - [ ] Breaking change
   - [ ] Documentation
   
   ## How to Test
   [Steps to test the changes]
   
   ## Screenshots/Demo
   [If applicable]
   ```

3. **Code Review**
   - Respond to feedback constructively
   - Make requested changes
   - Ask for clarification if needed

4. **Merge Criteria**
   - All tests pass
   - Code review approved
   - Documentation updated
   - No merge conflicts

## Issue Reporting

### Bug Reports
Include:
- Clear title
- Steps to reproduce
- Expected behavior
- Actual behavior
- System information (OS, .NET version)
- Screenshot if possible

```markdown
## Title: [Clear, specific bug description]

## Steps to Reproduce
1. [Step one]
2. [Step two]

## Expected Behavior
[What should happen]

## Actual Behavior
[What actually happens]

## System Information
- OS: Windows 10
- .NET Version: 8.0
- MonoGame Version: 3.8.1.303
```

### Feature Requests
Include:
- Clear description
- Use case / motivation
- Possible implementation
- Examples or mockups

## Project Guidelines

### Backwards Compatibility
- Maintain API compatibility when possible
- Document breaking changes
- Provide migration paths

### Performance
- Profile before optimizing
- Consider impact on all systems
- Document performance-critical sections

### Security
- Validate all input
- Don't hardcode sensitive data
- Use secure random number generation
- Report security issues privately

## Documentation

### Documentation Standards
- Keep documentation in sync with code
- Use clear, simple language
- Include examples
- Document edge cases and limitations

### Required Documentation
- Summary at top of class/method
- Parameters and return values
- Exceptions that might be thrown
- Usage examples for complex features

## Release Process

1. Update version in `CrystalSiege.csproj`
2. Update `CHANGELOG.md`
3. Tag release: `git tag v1.0.0`
4. Push tag: `git push origin v1.0.0`

## Resources

- [MonoGame Documentation](https://docs.monogame.net/)
- [C# Coding Guidelines](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style)
- [Git Workflow Guide](https://www.atlassian.com/git/tutorials/comparing-workflows)

## Questions?

- Check existing documentation (README.md, ARCHITECTURE.md)
- Review existing issues on GitHub
- Ask in project discussions
- Contact project maintainers

## License

By contributing, you agree that your contributions will be licensed under the same license as the project.

## Recognition

Contributors will be recognized in:
- CONTRIBUTORS.md file
- Release notes
- Project README

Thank you for helping make Crystal Siege better! 🎮
