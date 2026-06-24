using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CrystalSiege.Entities;
using CrystalSiege.Managers;
using CrystalSiege.Utils;
using CrystalSiege.UI;
using System;
using System.Collections.Generic;

namespace CrystalSiege
{
    public class GameMain : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch? spriteBatch;

        // Managers
        private GameStateManager gameState;
        private ResourceManager resources;
        private WaveManager waveManager;
        private TowerManager towerManager;
        private EnvironmentManager environmentManager;
        private AudioManager audioManager;
        private UIManager? uiManager;

        // Game entities
        private Crystal crystal;
        private List<Vector2> enemyPath;

        // UI Fonts
        private SpriteFont? gameFont;

        // Input States (for debouncing click/presses)
        private MouseState currentMouseState;
        private MouseState previousMouseState;
        private KeyboardState currentKeyboardState;
        private KeyboardState previousKeyboardState;

        // 3D Camera & Effects
        private BasicEffect? basic3DEffect;
        private Matrix viewMatrix;
        private Matrix projectionMatrix;
        private Vector3 cameraPosition;
        private Vector3 cameraTarget;

        // UI Effects & Animations
        private List<FloatingText> floatingTexts;
        private Vector3? hoverPlacementPos3D = null;
        private bool isHoverPlacementValid = false;

        public GameMain()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.Title = "Crystal Siege 3D - Elemental Defense";

            // Configure Graphics Device Settings for 3D
            graphics.PreferredBackBufferWidth = 800;
            graphics.PreferredBackBufferHeight = 600;
            graphics.GraphicsProfile = GraphicsProfile.Reach;
            graphics.ApplyChanges();

            // Initialize managers
            gameState = new GameStateManager();
            resources = new ResourceManager(400); // base gold
            enemyPath = Pathfinding.CreateWindingPath(800, 440); // bounds adjusted for HUD
            waveManager = new WaveManager(enemyPath);
            towerManager = new TowerManager();
            environmentManager = new EnvironmentManager();
            audioManager = new AudioManager();
            crystal = new Crystal(new Vector2(enemyPath[enemyPath.Count - 1].X - 40, enemyPath[enemyPath.Count - 1].Y));

            floatingTexts = new List<FloatingText>();
        }

        protected override void Initialize()
        {
            // Activate depth buffer
            graphics.PreferredBackBufferWidth = 800;
            graphics.PreferredBackBufferHeight = 600;
            graphics.ApplyChanges();

            GraphicsDevice.PresentationParameters.DepthStencilFormat = DepthFormat.Depth24;
            
            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            // Load spritefont
            try
            {
                gameFont = Content.Load<SpriteFont>("Arial");
            }
            catch
            {
                gameFont = null;
            }

            // Initialize environment decorations (trees, rocks, grass)
            environmentManager.Initialize(800, 440);

            // Start procedural background music
            audioManager.Initialize();
            audioManager.PlayMusic();

            // Setup Camera Matrices
            cameraPosition = new Vector3(400f, 480f, 580f); // Looking down from front-top
            cameraTarget = new Vector3(400f, 0f, 220f); // Centered on playfield
            viewMatrix = Matrix.CreateLookAt(cameraPosition, cameraTarget, Vector3.Up);
            projectionMatrix = Matrix.CreatePerspectiveFieldOfView(
                MathHelper.ToRadians(50f),
                GraphicsDevice.Viewport.AspectRatio,
                10f,
                1200f
            );

            // Initialize BasicEffect for 3D procedural rendering
            basic3DEffect = new BasicEffect(GraphicsDevice)
            {
                View = viewMatrix,
                Projection = projectionMatrix,
                VertexColorEnabled = true
            };

            // Setup Lighting
            basic3DEffect.LightingEnabled = true;
            basic3DEffect.DirectionalLight0.Enabled = true;
            basic3DEffect.DirectionalLight0.Direction = new Vector3(-0.8f, -1.2f, -0.6f);
            basic3DEffect.DirectionalLight0.DiffuseColor = new Vector3(0.9f, 0.9f, 0.85f);
            basic3DEffect.DirectionalLight0.SpecularColor = new Vector3(0.2f, 0.2f, 0.2f);
            basic3DEffect.AmbientLightColor = new Vector3(0.35f, 0.35f, 0.38f);

            // Initialize UIManager
            if (gameFont != null)
            {
                uiManager = new UIManager(gameState, resources, waveManager, towerManager, crystal, gameFont);
                
                // Subscribe to UI Action Events
                uiManager.OnPlayClicked += () => {
                    ResetGame();
                    gameState.ChangeState(GameState.Playing);
                };
                uiManager.OnResumeClicked += () => gameState.ChangeState(GameState.Playing);
                uiManager.OnRestartClicked += () => {
                    ResetGame();
                    gameState.ChangeState(GameState.Playing);
                };
                uiManager.OnMainMenuClicked += () => gameState.ChangeState(GameState.MainMenu);
                uiManager.OnStartWaveClicked += () => waveManager.StartWave();
                uiManager.OnToggleSpeed += () => {
                    if (uiManager != null)
                    {
                        uiManager.IsSpeedFast = !uiManager.IsSpeedFast;
                    }
                };
                uiManager.OnSelectShopTower += (type) => {
                    if (uiManager != null) uiManager.SelectedShopTower = type;
                };
                uiManager.OnUpgradeSelectedTower += () => {
                    if (uiManager != null && uiManager.SelectedTower != null)
                    {
                        Tower t = uiManager.SelectedTower;
                        int cost = t.GetUpgradeCost();
                        if (towerManager.UpgradeTower(t, resources))
                        {
                            SpawnFloatingText(new Vector3(t.Position.X, 40f, t.Position.Y), $"Lvl {t.Level} !", Color.LimeGreen);
                        }
                    }
                };
                uiManager.OnSellSelectedTower += () => {
                    if (uiManager != null && uiManager.SelectedTower != null)
                    {
                        Tower t = uiManager.SelectedTower;
                        int refund = t.GetSellValue();
                        towerManager.SellTower(t, resources);
                        SpawnFloatingText(new Vector3(t.Position.X, 35f, t.Position.Y), $"+{refund}g", Color.Gold);
                        uiManager.SelectedTower = null; // Clear selection
                    }
                };
            }

            // Hook Event Listeners for floating text pops
            resources.OnGoldChanged += (gold) => {
                // Spawn small stats updates
            };
            waveManager.OnEnemySpawned += (enemy) => {
                // Floating spawn alerts
            };
            waveManager.OnWaveStarted += () => {
                SpawnFloatingText(new Vector3(400f, 50f, 200f), $"VAGUE {waveManager.CurrentWave} DEBUTE !", Color.Orange);
            };
            waveManager.OnWaveCompleted += () => {
                // Wave completion bonus gold
                int bonus = 100 + (waveManager.CurrentWave * 30);
                resources.AddGold(bonus);
                SpawnFloatingText(new Vector3(400f, 40f, 200f), $"VAGUE REUSSIE ! +{bonus}g", Color.Gold);

                if (waveManager.CurrentWave >= 10)
                {
                    gameState.WinGame(resources.Gold + waveManager.EnemiesDefeated * 100);
                }
            };
            towerManager.OnTowerPlaced += (tower) => {
                SpawnFloatingText(new Vector3(tower.Position.X, 35f, tower.Position.Y), "Placee !", Color.Cyan);
            };

            // Start in Main Menu
            gameState.ChangeState(GameState.MainMenu);
        }

        private void ResetGame()
        {
            resources.Reset();
            waveManager.Reset();
            towerManager.Reset();
            crystal = new Crystal(new Vector2(enemyPath[enemyPath.Count - 1].X - 40, enemyPath[enemyPath.Count - 1].Y));
            floatingTexts.Clear();
            if (uiManager != null)
            {
                uiManager.SetCrystal(crystal);
                uiManager.SelectedTower = null;
                uiManager.SelectedShopTower = TowerType.Brasier;
                uiManager.IsSpeedFast = false;
            }
            gameState.Reset();
        }

        protected override void Update(GameTime gameTime)
        {
            currentMouseState = Mouse.GetState();
            currentKeyboardState = Keyboard.GetState();

            // Keyboard Exit and Pause controls
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
                Exit();

            if (currentKeyboardState.IsKeyDown(Keys.Escape) && previousKeyboardState.IsKeyUp(Keys.Escape))
            {
                if (gameState.CurrentState == GameState.Playing)
                    gameState.ChangeState(GameState.Paused);
                else if (gameState.CurrentState == GameState.Paused)
                    gameState.ChangeState(GameState.Playing);
            }

            // Quick Hotkeys for Tower Shop Selection
            if (gameState.CurrentState == GameState.Playing && uiManager != null)
            {
                if (currentKeyboardState.IsKeyDown(Keys.D1) && previousKeyboardState.IsKeyUp(Keys.D1))
                {
                    uiManager.SelectedShopTower = TowerType.Brasier;
                    uiManager.SelectedTower = null;
                }
                else if (currentKeyboardState.IsKeyDown(Keys.D2) && previousKeyboardState.IsKeyUp(Keys.D2))
                {
                    uiManager.SelectedShopTower = TowerType.Givre;
                    uiManager.SelectedTower = null;
                }
                else if (currentKeyboardState.IsKeyDown(Keys.D3) && previousKeyboardState.IsKeyUp(Keys.D3))
                {
                    uiManager.SelectedShopTower = TowerType.Eclair;
                    uiManager.SelectedTower = null;
                }

                // Space to start wave
                if (currentKeyboardState.IsKeyDown(Keys.Space) && previousKeyboardState.IsKeyUp(Keys.Space) && !waveManager.IsWaveActive)
                {
                    waveManager.StartWave();
                }
            }

            // Update UI manager menus
            if (uiManager != null)
            {
                uiManager.Update(gameTime, currentMouseState, previousMouseState);
            }

            // Update Game Logic
            if (gameState.CurrentState == GameState.Playing)
            {
                // Speed scale support (Run logic updates twice if speed is 2X)
                int iterations = (uiManager != null && uiManager.IsSpeedFast) ? 2 : 1;

                for (int it = 0; it < iterations; it++)
                {
                    UpdateGameLogic(gameTime);
                }

                // Process Mouse Inputs for Board Interaction (selection/placement)
                HandleBoardInteraction();
            }

            // Update floating visual texts
            audioManager.Update();

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            for (int i = floatingTexts.Count - 1; i >= 0; i--)
            {
                floatingTexts[i].Lifetime -= dt;
                floatingTexts[i].Position3D += new Vector3(0f, 15f * dt, 0f); // rise slowly
                if (floatingTexts[i].Lifetime <= 0f)
                {
                    floatingTexts.RemoveAt(i);
                }
            }

            // Save state for debouncing
            previousMouseState = currentMouseState;
            previousKeyboardState = currentKeyboardState;

            base.Update(gameTime);
        }

        private void UpdateGameLogic(GameTime gameTime)
        {
            if (gameState.IsGameOver || gameState.IsGameWon) return;

            environmentManager.Update(gameTime);
            waveManager.Update(gameTime);
            towerManager.Update(gameTime, waveManager.GetActiveEnemies());
            crystal.Update(gameTime);

            // Verify enemies reaching crystal
            foreach (Enemy enemy in waveManager.GetActiveEnemies())
            {
                if (enemy.HasReachedEnd() && !enemy.IsAlive)
                {
                    crystal.TakeDamage(12f);
                    SpawnFloatingText(new Vector3(crystal.Position.X, 35f, crystal.Position.Y), "-12 HP", Color.Red);

                    if (crystal.IsDestroyed)
                    {
                        gameState.GameOver("Le cristal sacré a été brisé !");
                    }
                }
                else if (!enemy.IsAlive)
                {
                    // Defeated! Earn gold
                    resources.AddGold(enemy.GoldReward);
                    SpawnFloatingText(new Vector3(enemy.Position.X, 15f, enemy.Position.Y), $"+{enemy.GoldReward}g", Color.Gold);
                    gameState.AddScore(enemy.GoldReward * 10);
                }
            }
        }

        private void HandleBoardInteraction()
        {
            if (uiManager == null) return;

            // Get Ray intersection on ground (Y=0)
            hoverPlacementPos3D = GetMouseGroundIntersection();

            if (hoverPlacementPos3D != null)
            {
                Vector2 pos2D = new Vector2(hoverPlacementPos3D.Value.X, hoverPlacementPos3D.Value.Z);

                // Placement boundary checks (avoiding bottom UI bar and top banner)
                bool insideBounds = pos2D.X > 20f && pos2D.X < 780f && pos2D.Y > 50f && pos2D.Y < 430f;

                // Validate placement
                float distToPath = GetDistanceToPath(pos2D);
                bool blockedByEnvironment = environmentManager.IsPositionBlocked(pos2D, 18);
                bool blockedByTower = towerManager.GetTowerAtPosition(pos2D, 30f) != null;
                
                int cost = uiManager.SelectedShopTower switch
                {
                    TowerType.Brasier => 100,
                    TowerType.Givre => 150,
                    TowerType.Eclair => 200,
                    _ => 100
                };
                bool canAfford = resources.CanAfford(cost);

                isHoverPlacementValid = insideBounds && (distToPath > 28f) && !blockedByEnvironment && !blockedByTower && canAfford;

                // Left click trigger
                if (currentMouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Released)
                {
                    // Filter click coordinates inside playable board area
                    if (currentMouseState.Position.Y > 40 && currentMouseState.Position.Y < 480)
                    {
                        // Check if clicked an existing placed tower
                        Tower? clickedTower = towerManager.GetTowerAtPosition(pos2D, 22f);
                        if (clickedTower != null)
                        {
                            uiManager.SelectedTower = clickedTower;
                        }
                        else
                        {
                            // Try placing selected shop tower
                            if (isHoverPlacementValid)
                            {
                                if (towerManager.PlaceTower(pos2D, uiManager.SelectedShopTower, resources))
                                {
                                    uiManager.SelectedTower = null; // Clear selection
                                }
                            }
                            else
                            {
                                // Clicked empty invalid ground, deselect active tower
                                uiManager.SelectedTower = null;
                            }
                        }
                    }
                }
            }
            else
            {
                isHoverPlacementValid = false;
            }
        }

        #region Renderings & Draw Pass

        protected override void Draw(GameTime gameTime)
        {
            // Clear buffer with deep space color and reset depth state
            GraphicsDevice.Clear(ClearOptions.Target | ClearOptions.DepthBuffer, new Color(15, 18, 30), 1.0f, 0);

            // 1. RENDER 3D GAME SCENE
            if (basic3DEffect != null && gameState.CurrentState != GameState.MainMenu)
            {
                // Reset standard rasterizer and depth stencil states for 3D
                GraphicsDevice.RasterizerState = RasterizerState.CullCounterClockwise;
                GraphicsDevice.DepthStencilState = DepthStencilState.Default;
                GraphicsDevice.BlendState = BlendState.Opaque;

                // Draw layered meadow terrain
                Geometry3D.DrawCube(GraphicsDevice, basic3DEffect, new Vector3(400f, -2f, 220f), new Vector3(850f, 4f, 460f), new Color(38, 78, 48));
                GraphicsRenderer.DrawGroundDetail3D(GraphicsDevice, basic3DEffect, 800, 440);

                // Draw Grey asphalt ribbon path segments
                for (int i = 0; i < enemyPath.Count - 1; i++)
                {
                    Vector3 start = new Vector3(enemyPath[i].X, 0.1f, enemyPath[i].Y);
                    Vector3 end = new Vector3(enemyPath[i + 1].X, 0.1f, enemyPath[i + 1].Y);
                    
                    Vector3 direction = end - start;
                    float distance = direction.Length();
                    direction.Normalize();
                    
                    float angle = (float)Math.Atan2(direction.Z, direction.X);
                    Vector3 center = (start + end) / 2f;
                    
                    Geometry3D.DrawCube(GraphicsDevice, basic3DEffect, center, new Vector3(distance, 0.2f, 24f), new Color(75, 75, 75), -angle);
                }

                // Draw Environment decorative trees/rocks
                foreach (var obj in environmentManager.GetObjects())
                {
                    Vector3 pos3D = new Vector3(obj.Position.X, 0f, obj.Position.Y);
                    if (obj.Type == EnvironmentType.Tree)
                    {
                        GraphicsRenderer.DrawTree3D(GraphicsDevice, basic3DEffect, pos3D);
                    }
                    else if (obj.Type == EnvironmentType.Rock)
                    {
                        GraphicsRenderer.DrawRock3D(GraphicsDevice, basic3DEffect, pos3D, (int)obj.Position.X);
                    }
                    else if (obj.Type == EnvironmentType.Grass)
                    {
                        GraphicsRenderer.DrawGrassPatch3D(GraphicsDevice, basic3DEffect, pos3D, (int)(obj.Position.X * 13 + obj.Position.Y));
                    }
                }

                // Draw Crystal
                Vector3 crystal3DPos = new Vector3(crystal.Position.X, 0f, crystal.Position.Y);
                GraphicsRenderer.DrawCrystal3D(GraphicsDevice, basic3DEffect, crystal3DPos, (float)gameTime.TotalGameTime.TotalSeconds);

                // Draw Towers
                foreach (Tower tower in towerManager.GetTowers())
                {
                    tower.Draw3D(GraphicsDevice, basic3DEffect, (float)gameTime.TotalGameTime.TotalSeconds);
                }

                // Draw Selected Tower's holographic Range Indicator
                if (uiManager != null && uiManager.SelectedTower != null)
                {
                    Vector3 selTowerPos = new Vector3(uiManager.SelectedTower.Position.X, 0.2f, uiManager.SelectedTower.Position.Y);
                    GraphicsRenderer.Draw3DCircleOutline(GraphicsDevice, basic3DEffect, selTowerPos, uiManager.SelectedTower.Range, Color.Lime * 0.4f);
                }

                // Draw Projectiles
                foreach (Projectile proj in towerManager.GetProjectiles())
                {
                    proj.Draw3D(GraphicsDevice, basic3DEffect);
                }

                // Draw Lightning Beams
                foreach (LightningBeam beam in towerManager.GetActiveBeams())
                {
                    GraphicsRenderer.Draw3DLightningBeam(GraphicsDevice, basic3DEffect, beam.Start, beam.End, beam.Color, (float)gameTime.TotalGameTime.TotalSeconds);
                }

                // Draw Enemies
                foreach (Enemy enemy in waveManager.GetActiveEnemies())
                {
                    if (!enemy.IsAlive) continue;
                    enemy.Draw3D(GraphicsDevice, basic3DEffect, (float)gameTime.TotalGameTime.TotalSeconds);
                }

                // Draw Placement Preview hover guides
                if (gameState.CurrentState == GameState.Playing && uiManager != null && hoverPlacementPos3D != null)
                {
                    // Check if mouse cursor is inside the board zone
                    if (currentMouseState.Position.Y > 40 && currentMouseState.Position.Y < 480)
                    {
                        Color guideColor = isHoverPlacementValid ? Color.Lime : Color.Red;
                        
                        // Draw guide range outline circle
                        int range = uiManager.SelectedShopTower switch
                        {
                            TowerType.Brasier => 140,
                            TowerType.Givre => 120,
                            TowerType.Eclair => 170,
                            _ => 140
                        };
                        GraphicsRenderer.Draw3DCircleOutline(GraphicsDevice, basic3DEffect, hoverPlacementPos3D.Value + new Vector3(0, 0.2f, 0), range, guideColor * 0.35f);

                        // Draw transparent placement base
                        Geometry3D.DrawCylinder(GraphicsDevice, basic3DEffect, hoverPlacementPos3D.Value, new Vector3(20, 2, 20), guideColor * 0.15f);
                    }
                }
            }

            // 2. RENDER 2D SCREEN-SPACE OVERLAYS (SpriteBatch)
            if (spriteBatch != null)
            {
                // Reset alpha blending state for 2D UI
                GraphicsDevice.BlendState = BlendState.AlphaBlend;

                spriteBatch.Begin();

                // Draw screen-space health bars for active enemies
                if (gameState.CurrentState == GameState.Playing)
                {
                    foreach (Enemy enemy in waveManager.GetActiveEnemies())
                    {
                        if (!enemy.IsAlive) continue;

                        float height = enemy.Type switch
                        {
                            EnemyType.Runner => 10f,
                            EnemyType.Warrior => 16f,
                            EnemyType.Golem => 24f,
                            EnemyType.Boss => 36f,
                            _ => 15f
                        };
                        Vector3 enemyTop3D = new Vector3(enemy.Position.X, height, enemy.Position.Y);
                        Vector2 screenPos = GraphicsRenderer.ProjectToScreen(GraphicsDevice, enemyTop3D, projectionMatrix, viewMatrix);

                        // Render small floating health bar
                        int barW = 28;
                        int barH = 4;
                        Rectangle bgRect = new Rectangle((int)screenPos.X - barW / 2, (int)screenPos.Y - 10, barW, barH);
                        TextureHelper.DrawFilledRectangle(spriteBatch, bgRect, Color.Red * 0.7f);

                        float pct = enemy.Health / enemy.MaxHealth;
                        Rectangle fillRect = new Rectangle((int)screenPos.X - barW / 2, (int)screenPos.Y - 10, (int)(barW * pct), barH);
                        TextureHelper.DrawFilledRectangle(spriteBatch, fillRect, Color.LimeGreen * 0.8f);
                    }

                    // Draw Crystal Health Bar above it in 3D
                    Vector3 crystalTop3D = new Vector3(crystal.Position.X, 33f, crystal.Position.Y);
                    Vector2 crysScreenPos = GraphicsRenderer.ProjectToScreen(GraphicsDevice, crystalTop3D, projectionMatrix, viewMatrix);
                    
                    int crysBarW = 42;
                    int crysBarH = 5;
                    Rectangle crysBg = new Rectangle((int)crysScreenPos.X - crysBarW / 2, (int)crysScreenPos.Y - 12, crysBarW, crysBarH);
                    TextureHelper.DrawFilledRectangle(spriteBatch, crysBg, Color.Red * 0.5f);
                    
                    float crysPct = crystal.Health / crystal.MaxHealth;
                    Rectangle crysFill = new Rectangle((int)crysScreenPos.X - crysBarW / 2, (int)crysScreenPos.Y - 12, (int)(crysBarW * crysPct), crysBarH);
                    TextureHelper.DrawFilledRectangle(spriteBatch, crysFill, Color.DeepSkyBlue * 0.9f);
                }

                // Draw floating visual numbers (damage, cash pops)
                if (gameFont != null)
                {
                    foreach (var ft in floatingTexts)
                    {
                        Vector2 screenPos = GraphicsRenderer.ProjectToScreen(GraphicsDevice, ft.Position3D, projectionMatrix, viewMatrix);
                        float textAlpha = MathHelper.Clamp(ft.Lifetime / ft.MaxLifetime, 0f, 1f);
                        
                        // Draw with tiny outline shadow
                        spriteBatch.DrawString(gameFont, ft.Text, screenPos + new Vector2(1, 1), Color.Black * textAlpha * 0.8f, 0f, Vector2.Zero, 0.75f, SpriteEffects.None, 0f);
                        spriteBatch.DrawString(gameFont, ft.Text, screenPos, ft.Color * textAlpha, 0f, Vector2.Zero, 0.75f, SpriteEffects.None, 0f);
                    }
                }

                // Draw UIManager screens and HUD panels
                if (uiManager != null)
                {
                    uiManager.Draw(spriteBatch, gameTime);
                }

                spriteBatch.End();
            }

            base.Draw(gameTime);
        }

        protected override void UnloadContent()
        {
            audioManager.Dispose();
            base.UnloadContent();
        }

        #endregion

        #region Mathematics Helpers

        private Vector3? GetMouseGroundIntersection()
        {
            MouseState mouse = Mouse.GetState();
            
            // Map viewport unprojection coordinates
            Vector3 nearSource = new Vector3(mouse.X, mouse.Y, 0f);
            Vector3 farSource = new Vector3(mouse.X, mouse.Y, 1f);

            Vector3 nearPoint = GraphicsDevice.Viewport.Unproject(nearSource, projectionMatrix, viewMatrix, Matrix.Identity);
            Vector3 farPoint = GraphicsDevice.Viewport.Unproject(farSource, projectionMatrix, viewMatrix, Matrix.Identity);

            Vector3 direction = farPoint - nearPoint;
            if (direction != Vector3.Zero)
                direction.Normalize();

            // Intersect ray with ground plane Y = 0
            if (Math.Abs(direction.Y) < 0.0001f) return null;

            float t = -nearPoint.Y / direction.Y;
            if (t < 0) return null; // Behind camera view

            return nearPoint + direction * t;
        }

        private float GetDistanceToPath(Vector2 p)
        {
            float minDist = float.MaxValue;
            for (int i = 0; i < enemyPath.Count - 1; i++)
            {
                Vector2 v = enemyPath[i];
                Vector2 w = enemyPath[i + 1];

                float l2 = Vector2.DistanceSquared(v, w);
                if (l2 == 0) continue;

                float t = MathHelper.Clamp(Vector2.Dot(p - v, w - v) / l2, 0f, 1f);
                Vector2 projection = v + t * (w - v);
                
                float dist = Vector2.Distance(p, projection);
                if (dist < minDist) minDist = dist;
            }
            return minDist;
        }

        private void SpawnFloatingText(Vector3 position3D, string text, Color color)
        {
            floatingTexts.Add(new FloatingText(position3D, text, color, 1.2f));
        }

        #endregion
    }

    /// <summary>
    /// Struct representing a floating feedback label (e.g., damage numbers, gold cash gained).
    /// </summary>
    public class FloatingText
    {
        public Vector3 Position3D { get; set; }
        public string Text { get; set; }
        public Color Color { get; set; }
        public float Lifetime { get; set; }
        public float MaxLifetime { get; set; }

        public FloatingText(Vector3 position3D, string text, Color color, float lifetime)
        {
            Position3D = position3D;
            Text = text;
            Color = color;
            Lifetime = lifetime;
            MaxLifetime = lifetime;
        }
    }
}
