# Crystal Siege - Configuration Guide

This document explains the various configuration files in the Crystal Siege project.

## Project Configuration Files

### 1. CrystalSiege.csproj
The MSBuild project file that defines the project structure and dependencies.

```xml
<PropertyGroup>
  <OutputType>Exe</OutputType>
  <TargetFramework>net8.0</TargetFramework>
  <Nullable>enable</Nullable>
  <RootNamespace>CrystalSiege</RootNamespace>
  <Version>1.0.0</Version>
</PropertyGroup>
```

**Key Settings:**
- `TargetFramework`: Set to net8.0 for latest .NET version
- `Nullable`: Enabled for null safety
- `Version`: Update before releases

### 2. .vscode/settings.json
VS Code workspace settings for consistent development experience.

```json
{
    "editor.formatOnSave": true,
    "editor.defaultFormatter": "ms-dotnettools.csharp",
    "[csharp]": {
        "editor.defaultFormatter": "ms-dotnettools.csharp",
        "editor.formatOnSave": true
    },
    "omnisharp.enableRoslynAnalyzers": true,
    "omnisharp.enableEditorConfigSupport": true
}
```

**Features:**
- Auto-format on save
- C# analyzer enabled
- EditorConfig support

### 3. .vscode/launch.json
Debug configuration for VS Code debugger.

```json
{
    "version": "0.2.0",
    "configurations": [
        {
            "name": ".NET Core Launch (console)",
            "type": "cppdbg",
            "request": "launch",
            "program": "${workspaceFolder}/bin/Debug/net8.0/CrystalSiege.exe"
        }
    ]
}
```

**Usage:**
- Press F5 to start debugging
- Set breakpoints with Ctrl+K Ctrl+B
- Step through code with F10/F11

### 4. .vscode/tasks.json
Task definitions for building and running the project.

```json
{
    "version": "2.0.0",
    "tasks": [
        {
            "label": "Build",
            "command": "dotnet",
            "args": ["build"],
            "group": {
                "kind": "build",
                "isDefault": true
            }
        },
        {
            "label": "Run Crystal Siege",
            "command": "dotnet",
            "args": ["run"]
        }
    ]
}
```

**Available Tasks:**
- `Build` - Compile the project
- `Run Crystal Siege` - Build and run the game
- `Clean` - Remove build artifacts
- `Restore` - Restore NuGet dependencies
- `Watch` - Watch mode for development

**Run a task:**
- Press Ctrl+Shift+B to run default build task
- Press Ctrl+Shift+D to open task palette

### 5. .gitignore
Specifies files and directories to exclude from version control.

```
[Dd]ebug/
[Rr]elease/
bin/
obj/
*.generated.cs
.vs/
.vscode/
*.suo
```

**Common exclusions:**
- Build output (`bin/`, `obj/`)
- IDE settings (`.vs/`)
- Generated files
- Personal workspace settings

### 6. Content/Content.mgcb
MonoGame Content Builder project file for managing game assets.

```
/outputDir:bin/$(Platform)
/intermediateDir:obj/$(Platform)
/platform:DesktopGL
/profile:Reach
/compress:False
```

**Configuration Options:**
- `outputDir` - Where compiled assets are placed
- `platform` - Target platform (DesktopGL, WindowsDX, etc.)
- `profile` - Graphics profile (Reach or HiDef)
- `compress` - Whether to compress textures

## Game Configuration

### GameMain Configuration

Key settings in `GameMain.cs`:

```csharp
// Window settings
Window.Title = "Crystal Siege - Tower Defense";
graphics.PreferredBackBufferWidth = 800;
graphics.PreferredBackBufferHeight = 600;

// Game settings
private const int CRYSTAL_HEALTH_THRESHOLD = 20;
private int consecutiveWavesWon = 0;

// Manager initialization
resources = new ResourceManager(500);  // Starting gold
crystal = new Crystal(position);
```

### Manager Configuration

#### ResourceManager
```csharp
public ResourceManager(int initialGold = 500)
{
    Gold = initialGold;
    MaxGold = 10000;
}
```

Configure initial gold and maximum resource cap.

#### WaveManager
```csharp
// In StartWave():
enemiesToSpawnThisWave = 3 + (CurrentWave / 2);
spawnInterval = Math.Max(0.5f, 1.5f - (CurrentWave * 0.1f));
```

Adjust wave difficulty and spawning rate.

#### TowerManager
```csharp
// Tower targeting
private float GetTargetDistance(Tower tower) => tower.Range;

// Projectile parameters
new Projectile(id, start, target, 300f, damage, type);  // 300f is projectile speed
```

## Environment Variables

You can set environment variables to control game behavior:

```bash
# Windows PowerShell
$env:CRYSTAL_SIEGE_DEBUG = "true"
$env:CRYSTAL_SIEGE_FULLSCREEN = "false"

# Windows CMD
set CRYSTAL_SIEGE_DEBUG=true
set CRYSTAL_SIEGE_FULLSCREEN=false

# Linux/macOS
export CRYSTAL_SIEGE_DEBUG=true
export CRYSTAL_SIEGE_FULLSCREEN=false
```

**Supported Variables:**
- `CRYSTAL_SIEGE_DEBUG` - Enable debug logging
- `CRYSTAL_SIEGE_FULLSCREEN` - Run in fullscreen mode
- `CRYSTAL_SIEGE_RESOLUTION` - Set resolution (e.g., "1280x720")

## Build Configuration

### Debug Build
```bash
dotnet build --configuration Debug
```

- Includes debug symbols
- Slower performance
- Better for development

### Release Build
```bash
dotnet build --configuration Release
```

- Optimized code
- No debug symbols
- Better performance

## Platform-Specific Configuration

### Windows
```xml
<!-- In CrystalSiege.csproj -->
<ItemGroup Condition="$([MSBuild]::IsOsPlatform('Windows'))">
    <!-- Windows-specific dependencies -->
</ItemGroup>
```

### Linux
```bash
# May need additional dependencies
sudo apt-get install libsdl2-2.0-0 libsdl2-dev
```

### macOS
```bash
# Might need specific framework versions
```

## Profiling Configuration

To enable performance profiling:

```csharp
// In GameMain.cs
private readonly Stopwatch frameTimer = new();

protected override void Update(GameTime gameTime)
{
    frameTimer.Start();
    // ... update code ...
    frameTimer.Stop();
    
    if (frameTimer.ElapsedMilliseconds > 16) // >60fps threshold
        Debug.WriteLine($"Slow frame: {frameTimer.ElapsedMilliseconds}ms");
}
```

## Configuration Best Practices

1. **Use Constants**: Define magic numbers as constants
   ```csharp
   private const float TOWER_RANGE = 150f;
   private const int TOWER_BASE_DAMAGE = 10;
   ```

2. **Use Configuration Classes**: For complex settings
   ```csharp
   public class GameConfig
   {
       public float TowerRange { get; set; } = 150f;
       public int BaseDamage { get; set; } = 10;
   }
   ```

3. **External Configuration**: For easy tweaking
   ```csharp
   // Load from JSON file
   var config = JsonSerializer.Deserialize<GameConfig>(File.ReadAllText("config.json"));
   ```

4. **Environment-Specific**: Different configs for dev/prod
   ```csharp
   if (IsDevelopment)
       LoadDebugConfig();
   else
       LoadReleaseConfig();
   ```

## Troubleshooting Configuration Issues

### Issue: Project won't build
**Solution:**
- Run `dotnet clean`
- Run `dotnet restore`
- Check .csproj syntax

### Issue: Debugger won't attach
**Solution:**
- Verify launch.json configuration
- Check "program" path matches build output
- Rebuild project before debugging

### Issue: Wrong resolution on startup
**Solution:**
- Check Graphics settings in Initialize()
- Verify monitor supports requested resolution
- Check GameMain constructor configuration

## Configuration Files Summary

| File | Purpose | Editable |
|------|---------|----------|
| CrystalSiege.csproj | Project definition | Yes |
| .vscode/settings.json | IDE configuration | Yes |
| .vscode/launch.json | Debug configuration | Yes |
| .vscode/tasks.json | Build tasks | Yes |
| .gitignore | VCS exclusions | Yes |
| Content/Content.mgcb | Asset management | Sometimes |

## Quick Reference

**Change game resolution:**
```csharp
graphics.PreferredBackBufferWidth = 1280;
graphics.PreferredBackBufferHeight = 720;
```

**Change window title:**
```csharp
Window.Title = "Custom Title";
```

**Enable fullscreen:**
```csharp
graphics.IsFullScreen = true;
```

**Change starting gold:**
```csharp
resources = new ResourceManager(1000);  // 1000 instead of 500
```

For more information, see:
- [GETTING_STARTED.md](GETTING_STARTED.md)
- [ARCHITECTURE.md](ARCHITECTURE.md)
- [MonoGame Documentation](https://docs.monogame.net/)
