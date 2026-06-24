using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CrystalSiege.Managers;
using CrystalSiege.Entities;
using CrystalSiege.Utils;
using System;
using System.Collections.Generic;

namespace CrystalSiege.UI
{
    /// <summary>
    /// Manages screens, inputs, and drawing of the user interface overlay.
    /// Uses Glassmorphism styling and interactive buttons.
    /// </summary>
    public class UIManager
    {
        // Managers & Entities
        private GameStateManager gameState;
        private ResourceManager resources;
        private WaveManager waveManager;
        private TowerManager towerManager;
        private Crystal crystal;

        public void SetCrystal(Crystal newCrystal)
        {
            this.crystal = newCrystal;
        }

        // UI Fonts
        private SpriteFont font;

        // State Action Events (to notify GameMain)
        public event Action? OnPlayClicked;
        public event Action? OnResumeClicked;
        public event Action? OnRestartClicked;
        public event Action? OnMainMenuClicked;
        public event Action? OnStartWaveClicked;
        public event Action? OnToggleSpeed;
        public event Action<TowerType>? OnSelectShopTower;
        public event Action? OnUpgradeSelectedTower;
        public event Action? OnSellSelectedTower;

        // Screen Buttons
        private List<UIButton> mainMenuButtons;
        private List<UIButton> helpScreenButtons;
        private List<UIButton> pauseButtons;
        private List<UIButton> gameOverButtons;
        private List<UIButton> victoryButtons;

        // HUD Buttons
        private UIButton? startWaveButton;
        private UIButton? speedButton;
        private UIButton? pauseHUDButton;
        private UIButton? upgradeButton;
        private UIButton? sellButton;

        // Shop selection parameters
        public TowerType SelectedShopTower { get; set; } = TowerType.Brasier;
        public Tower? SelectedTower { get; set; } = null;
        public bool IsSpeedFast { get; set; } = false;

        private string helpText = "";
        private bool showHelp = false;

        public UIManager(GameStateManager gameState, ResourceManager resources, WaveManager waveManager, 
            TowerManager towerManager, Crystal crystal, SpriteFont font)
        {
            this.gameState = gameState;
            this.resources = resources;
            this.waveManager = waveManager;
            this.towerManager = towerManager;
            this.crystal = crystal;
            this.font = font;

            mainMenuButtons = new List<UIButton>();
            helpScreenButtons = new List<UIButton>();
            pauseButtons = new List<UIButton>();
            gameOverButtons = new List<UIButton>();
            victoryButtons = new List<UIButton>();

            InitializeLayout();
        }

        private void InitializeLayout()
        {
            int screenWidth = 800;

            // Main Menu Buttons
            var btnPlay = new UIButton(new Rectangle(screenWidth / 2 - 100, 260, 200, 45), "JOUER");
            btnPlay.OnClick += () => OnPlayClicked?.Invoke();
            mainMenuButtons.Add(btnPlay);

            var btnHelp = new UIButton(new Rectangle(screenWidth / 2 - 100, 320, 200, 45), "CONTRÔLES / AIDE");
            btnHelp.OnClick += () => showHelp = true;
            mainMenuButtons.Add(btnHelp);

            var btnExit = new UIButton(new Rectangle(screenWidth / 2 - 100, 380, 200, 45), "QUITTER");
            btnExit.OnClick += () => Environment.Exit(0);
            mainMenuButtons.Add(btnExit);

            // Help Back Button
            var btnBack = new UIButton(new Rectangle(screenWidth / 2 - 100, 480, 200, 45), "RETOUR");
            btnBack.OnClick += () => showHelp = false;
            helpScreenButtons.Add(btnBack);

            // Pause Buttons
            var btnResume = new UIButton(new Rectangle(screenWidth / 2 - 100, 240, 200, 45), "REPRENDRE");
            btnResume.OnClick += () => OnResumeClicked?.Invoke();
            pauseButtons.Add(btnResume);

            var btnRestart = new UIButton(new Rectangle(screenWidth / 2 - 100, 300, 200, 45), "RECOMMENCER");
            btnRestart.OnClick += () => OnRestartClicked?.Invoke();
            pauseButtons.Add(btnRestart);

            var btnMenu = new UIButton(new Rectangle(screenWidth / 2 - 100, 360, 200, 45), "MENU PRINCIPAL");
            btnMenu.OnClick += () => OnMainMenuClicked?.Invoke();
            pauseButtons.Add(btnMenu);

            // Game Over Buttons
            var btnReplayOver = new UIButton(new Rectangle(screenWidth / 2 - 100, 350, 200, 45), "RÉESSAYER");
            btnReplayOver.OnClick += () => OnRestartClicked?.Invoke();
            gameOverButtons.Add(btnReplayOver);

            var btnMenuOver = new UIButton(new Rectangle(screenWidth / 2 - 100, 410, 200, 45), "MENU PRINCIPAL");
            btnMenuOver.OnClick += () => OnMainMenuClicked?.Invoke();
            gameOverButtons.Add(btnMenuOver);

            // Victory Buttons
            var btnReplayWin = new UIButton(new Rectangle(screenWidth / 2 - 100, 350, 200, 45), "RECOMMENCER");
            btnReplayWin.OnClick += () => OnRestartClicked?.Invoke();
            victoryButtons.Add(btnReplayWin);

            var btnMenuWin = new UIButton(new Rectangle(screenWidth / 2 - 100, 410, 200, 45), "MENU PRINCIPAL");
            btnMenuWin.OnClick += () => OnMainMenuClicked?.Invoke();
            victoryButtons.Add(btnMenuWin);

            // HUD Buttons
            startWaveButton = new UIButton(new Rectangle(280, 525, 120, 35), "LANCER VAGUE");
            startWaveButton.OnClick += () => OnStartWaveClicked?.Invoke();

            speedButton = new UIButton(new Rectangle(410, 525, 100, 35), "VITESSE : 1X");
            speedButton.OnClick += () => OnToggleSpeed?.Invoke();

            pauseHUDButton = new UIButton(new Rectangle(screenWidth - 105, 7, 95, 30), "PAUSE");
            pauseHUDButton.OnClick += () => gameState.ChangeState(GameState.Paused);

            upgradeButton = new UIButton(new Rectangle(screenWidth - 250, 500, 100, 32), "AMÉLIORER");
            upgradeButton.OnClick += () => OnUpgradeSelectedTower?.Invoke();

            sellButton = new UIButton(new Rectangle(screenWidth - 140, 500, 90, 32), "VENDRE");
            sellButton.OnClick += () => OnSellSelectedTower?.Invoke();

            helpText = "DÉFANDEZ LE CRISTAL EN PLACANT DES TOURELLES ÉLÉMENTAIRES :\n\n" +
                       "- TOUR DE BRASIER (100 Or) : Inflige de gros dégâts de feu. Améliorée,\n" +
                       "  elle touche une zone élargie et brûle les ennemis sur la durée.\n" +
                       "- TOUR DE GIVRE (150 Or) : Tire des éclats de glace ralentissant\n" +
                       "  la cible. Niveau max: gèle plusieurs monstres en zone.\n" +
                       "- TOUR D'ÉCLAIR (200 Or) : Attaque très rapide projetant des\n" +
                       "  arcs électriques qui rebondissent sur les ennemis proches.\n\n" +
                       "CONTRÔLES :\n" +
                       "- Clic gauche sur la boutique ou Touches 1, 2, 3 pour sélectionner une tour.\n" +
                       "- Clic gauche sur la carte pour la placer (cercle vert=OK, rouge=bloqué).\n" +
                       "- Clic gauche sur une tour posée pour l'améliorer ou la vendre.\n" +
                       "- Raccourci ESPACE : Lancer la vague | ÉCHAP : Pause / Retour.";
        }

        public void Update(GameTime gameTime, MouseState mouseState, MouseState prevMouseState)
        {
            if (showHelp)
            {
                foreach (var btn in helpScreenButtons)
                    btn.Update(mouseState, prevMouseState, gameTime);
                return;
            }

            switch (gameState.CurrentState)
            {
                case GameState.MainMenu:
                    foreach (var btn in mainMenuButtons)
                        btn.Update(mouseState, prevMouseState, gameTime);
                    break;

                case GameState.Paused:
                    foreach (var btn in pauseButtons)
                        btn.Update(mouseState, prevMouseState, gameTime);
                    break;

                case GameState.GameOver:
                    foreach (var btn in gameOverButtons)
                        btn.Update(mouseState, prevMouseState, gameTime);
                    break;

                case GameState.Victory:
                    foreach (var btn in victoryButtons)
                        btn.Update(mouseState, prevMouseState, gameTime);
                    break;

                case GameState.Playing:
                    // Update HUD buttons
                    if (startWaveButton != null)
                    {
                        startWaveButton.IsEnabled = !waveManager.IsWaveActive;
                        startWaveButton.Update(mouseState, prevMouseState, gameTime);
                    }

                    if (speedButton != null)
                    {
                        speedButton.Text = IsSpeedFast ? "VITESSE : 2X" : "VITESSE : 1X";
                        speedButton.Update(mouseState, prevMouseState, gameTime);
                    }

                    if (pauseHUDButton != null)
                        pauseHUDButton.Update(mouseState, prevMouseState, gameTime);

                    // Update Selection buttons
                    if (SelectedTower != null)
                    {
                        if (upgradeButton != null)
                        {
                            int cost = SelectedTower.GetUpgradeCost();
                            upgradeButton.Text = $"AMÉL. ({cost})";
                            upgradeButton.IsEnabled = resources.CanAfford(cost);
                            upgradeButton.Update(mouseState, prevMouseState, gameTime);
                        }

                        if (sellButton != null)
                        {
                            sellButton.Text = $"VENDRE (+{SelectedTower.GetSellValue()})";
                            sellButton.Update(mouseState, prevMouseState, gameTime);
                        }
                    }

                    // Check clicking on the Shop Cards
                    if (mouseState.LeftButton == ButtonState.Pressed && prevMouseState.LeftButton == ButtonState.Released)
                    {
                        Rectangle shopBrasier = new Rectangle(10, 495, 80, 85);
                        Rectangle shopGivre = new Rectangle(95, 495, 80, 85);
                        Rectangle shopEclair = new Rectangle(180, 495, 80, 85);

                        Point clickPt = mouseState.Position;

                        if (shopBrasier.Contains(clickPt))
                        {
                            SelectedShopTower = TowerType.Brasier;
                            OnSelectShopTower?.Invoke(TowerType.Brasier);
                            SelectedTower = null; // deselect active tower
                        }
                        else if (shopGivre.Contains(clickPt))
                        {
                            SelectedShopTower = TowerType.Givre;
                            OnSelectShopTower?.Invoke(TowerType.Givre);
                            SelectedTower = null;
                        }
                        else if (shopEclair.Contains(clickPt))
                        {
                            SelectedShopTower = TowerType.Eclair;
                            OnSelectShopTower?.Invoke(TowerType.Eclair);
                            SelectedTower = null;
                        }
                    }
                    break;
            }
        }

        public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
        {
            if (showHelp)
            {
                DrawHelpScreen(spriteBatch);
                return;
            }

            switch (gameState.CurrentState)
            {
                case GameState.MainMenu:
                    DrawMainMenu(spriteBatch, gameTime);
                    break;

                case GameState.Paused:
                    // Render game under translucent overlay
                    DrawTranslucentOverlay(spriteBatch, Color.Black * 0.5f);
                    DrawPauseMenu(spriteBatch);
                    break;

                case GameState.GameOver:
                    DrawTranslucentOverlay(spriteBatch, Color.DarkRed * 0.45f);
                    DrawGameOverScreen(spriteBatch);
                    break;

                case GameState.Victory:
                    DrawTranslucentOverlay(spriteBatch, Color.DarkBlue * 0.4f);
                    DrawVictoryScreen(spriteBatch);
                    break;

                case GameState.Playing:
                    DrawHUD(spriteBatch, gameTime);
                    break;
            }
        }

        #region Screen Renderings

        private void DrawMainMenu(SpriteBatch spriteBatch, GameTime gameTime)
        {
            // Dark elegant blue background
            TextureHelper.DrawFilledRectangle(spriteBatch, new Rectangle(0, 0, 800, 600), new Color(12, 16, 28));

            // Animated title crystal rotation effect
            float time = (float)gameTime.TotalGameTime.TotalSeconds;
            float pulse = (float)Math.Sin(time * 2f) * 5f;

            // Draw Title Logo with glow
            string titleText = "CRYSTAL SIEGE";
            Vector2 titleSize = font.MeasureString(titleText);
            Vector2 titlePos = new Vector2(400 - titleSize.X / 2f, 120 + pulse);
            
            // Red/Gold glow
            spriteBatch.DrawString(font, titleText, titlePos + new Vector2(2, 2), Color.DarkGoldenrod);
            spriteBatch.DrawString(font, titleText, titlePos, Color.Gold);

            // Subtitle
            string subText = "3D low-poly defense magique";
            Vector2 subSize = font.MeasureString(subText) * 0.8f;
            spriteBatch.DrawString(font, subText, new Vector2(400 - subSize.X / 2f, 180 + pulse), Color.Cyan * 0.7f, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);

            // Buttons
            foreach (var btn in mainMenuButtons)
                btn.Draw(spriteBatch, font);
        }

        private void DrawHelpScreen(SpriteBatch spriteBatch)
        {
            TextureHelper.DrawFilledRectangle(spriteBatch, new Rectangle(0, 0, 800, 600), new Color(10, 14, 25));

            string title = "COMMENT JOUER";
            Vector2 titleSize = font.MeasureString(title);
            spriteBatch.DrawString(font, title, new Vector2(400 - titleSize.X / 2f, 40), Color.Cyan);

            // Help info panel
            Rectangle panel = new Rectangle(50, 100, 700, 360);
            TextureHelper.DrawFilledRectangle(spriteBatch, panel, Color.White * 0.05f);
            
            // Draw border
            DrawRectangleOutline(spriteBatch, panel, Color.Cyan * 0.2f, 1);

            spriteBatch.DrawString(font, helpText, new Vector2(70, 120), Color.White * 0.85f, 0f, Vector2.Zero, 0.85f, SpriteEffects.None, 0f);

            foreach (var btn in helpScreenButtons)
                btn.Draw(spriteBatch, font);
        }

        private void DrawPauseMenu(SpriteBatch spriteBatch)
        {
            Rectangle panel = new Rectangle(250, 150, 300, 300);
            TextureHelper.DrawFilledRectangle(spriteBatch, panel, Color.Black * 0.6f);
            DrawRectangleOutline(spriteBatch, panel, Color.White * 0.25f, 2);

            string title = "PAUSE";
            Vector2 size = font.MeasureString(title);
            spriteBatch.DrawString(font, title, new Vector2(400 - size.X / 2f, 180), Color.Yellow);

            foreach (var btn in pauseButtons)
                btn.Draw(spriteBatch, font);
        }

        private void DrawGameOverScreen(SpriteBatch spriteBatch)
        {
            Rectangle panel = new Rectangle(200, 100, 400, 400);
            TextureHelper.DrawFilledRectangle(spriteBatch, panel, Color.Black * 0.75f);
            DrawRectangleOutline(spriteBatch, panel, Color.Red * 0.4f, 2);

            string title = "DÉFAITE !";
            Vector2 size = font.MeasureString(title);
            spriteBatch.DrawString(font, title, new Vector2(400 - size.X / 2f, 130), Color.Red);

            string subtitle = "Le cristal a été anéanti.";
            Vector2 subSize = font.MeasureString(subtitle) * 0.8f;
            spriteBatch.DrawString(font, subtitle, new Vector2(400 - subSize.X / 2f, 180), Color.White * 0.7f, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);

            // Display statistics
            int yOffset = 230;
            spriteBatch.DrawString(font, $"Vagues survécues : {waveManager.CurrentWave - 1}", new Vector2(230, yOffset), Color.White * 0.9f, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, $"Monstres éliminés : {waveManager.EnemiesDefeated}", new Vector2(230, yOffset + 30), Color.White * 0.9f, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, $"Score final : {gameState.Score}", new Vector2(230, yOffset + 60), Color.Gold, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);

            foreach (var btn in gameOverButtons)
                btn.Draw(spriteBatch, font);
        }

        private void DrawVictoryScreen(SpriteBatch spriteBatch)
        {
            Rectangle panel = new Rectangle(200, 100, 400, 400);
            TextureHelper.DrawFilledRectangle(spriteBatch, panel, Color.Black * 0.75f);
            DrawRectangleOutline(spriteBatch, panel, Color.Gold * 0.4f, 2);

            string title = "VICTOIRE !";
            Vector2 size = font.MeasureString(title);
            spriteBatch.DrawString(font, title, new Vector2(400 - size.X / 2f, 130), Color.Gold);

            string subtitle = "Vous avez protégé le cristal divin !";
            Vector2 subSize = font.MeasureString(subtitle) * 0.8f;
            spriteBatch.DrawString(font, subtitle, new Vector2(400 - subSize.X / 2f, 180), Color.LimeGreen * 0.8f, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);

            // Display statistics
            int yOffset = 230;
            spriteBatch.DrawString(font, $"Vagues complétées : {waveManager.CurrentWave}", new Vector2(230, yOffset), Color.White * 0.9f, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, $"Monstres éliminés : {waveManager.EnemiesDefeated}", new Vector2(230, yOffset + 30), Color.White * 0.9f, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, $"Score final : {gameState.Score}", new Vector2(230, yOffset + 60), Color.Gold, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);

            foreach (var btn in victoryButtons)
                btn.Draw(spriteBatch, font);
        }

        #endregion

        #region HUD & Game Interface

        private void DrawHUD(SpriteBatch spriteBatch, GameTime gameTime)
        {
            // 1. Draw Top Banner (Glassmorphism stats)
            Rectangle topBanner = new Rectangle(0, 0, 800, 42);
            TextureHelper.DrawFilledRectangle(spriteBatch, topBanner, Color.Black * 0.5f);
            TextureHelper.DrawFilledRectangle(spriteBatch, new Rectangle(0, 41, 800, 1), Color.White * 0.15f); // bottom underline

            // Draw Stats
            spriteBatch.DrawString(font, $"Or : {resources.Gold} g", new Vector2(15, 10), Color.Gold, 0f, Vector2.Zero, 0.85f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, $"Vague : {waveManager.CurrentWave}", new Vector2(170, 10), Color.LightCyan, 0f, Vector2.Zero, 0.85f, SpriteEffects.None, 0f);

            // Draw Crystal HP Bar
            spriteBatch.DrawString(font, "Cristal HP :", new Vector2(300, 10), Color.White * 0.9f, 0f, Vector2.Zero, 0.85f, SpriteEffects.None, 0f);
            Rectangle hpBarBg = new Rectangle(400, 12, 180, 18);
            TextureHelper.DrawFilledRectangle(spriteBatch, hpBarBg, Color.Red * 0.4f);

            float hpPct = MathHelper.Clamp(crystal.Health / crystal.MaxHealth, 0f, 1f);
            Rectangle hpBarFill = new Rectangle(400, 12, (int)(180 * hpPct), 18);
            TextureHelper.DrawFilledRectangle(spriteBatch, hpBarFill, Color.Lerp(Color.Red, Color.LimeGreen, hpPct));
            DrawRectangleOutline(spriteBatch, hpBarBg, Color.White * 0.2f, 1);

            string hpText = $"{(int)crystal.Health}/{(int)crystal.MaxHealth}";
            Vector2 hpTextSize = font.MeasureString(hpText) * 0.65f;
            spriteBatch.DrawString(font, hpText, new Vector2(490 - hpTextSize.X / 2f, 13), Color.White, 0f, Vector2.Zero, 0.65f, SpriteEffects.None, 0f);

            if (pauseHUDButton != null)
                pauseHUDButton.Draw(spriteBatch, font);

            // 2. Draw Bottom Banner (Shop and actions)
            Rectangle bottomBanner = new Rectangle(0, 480, 800, 120);
            TextureHelper.DrawFilledRectangle(spriteBatch, bottomBanner, Color.Black * 0.55f);
            TextureHelper.DrawFilledRectangle(spriteBatch, new Rectangle(0, 480, 800, 1), Color.White * 0.15f); // top line

            // Shop title
            spriteBatch.DrawString(font, "BOUTIQUE DE TOURELLES", new Vector2(10, 483), Color.Cyan * 0.7f, 0f, Vector2.Zero, 0.65f, SpriteEffects.None, 0f);

            // Shop Cards (Brasier, Givre, Eclair)
            DrawShopCard(spriteBatch, new Rectangle(10, 497, 80, 95), TowerType.Brasier, "1", "Brasier", 100);
            DrawShopCard(spriteBatch, new Rectangle(95, 497, 80, 95), TowerType.Givre, "2", "Givre", 150);
            DrawShopCard(spriteBatch, new Rectangle(180, 497, 80, 95), TowerType.Eclair, "3", "Eclair", 200);

            // Draw HUD action buttons
            if (startWaveButton != null)
                startWaveButton.Draw(spriteBatch, font);

            if (speedButton != null)
                speedButton.Draw(spriteBatch, font);

            // Draw Wave progress bar
            if (waveManager.IsWaveActive)
            {
                Rectangle progBar = new Rectangle(280, 500, 230, 8);
                TextureHelper.DrawFilledRectangle(spriteBatch, progBar, Color.White * 0.1f);
                TextureHelper.DrawFilledRectangle(spriteBatch, new Rectangle(280, 500, (int)(230 * waveManager.WaveProgress), 8), Color.Cyan * 0.6f);
                DrawRectangleOutline(spriteBatch, progBar, Color.White * 0.15f, 1);
            }
            else
            {
                spriteBatch.DrawString(font, "En attente du prochain combat...", new Vector2(285, 498), Color.Yellow * 0.7f, 0f, Vector2.Zero, 0.65f, SpriteEffects.None, 0f);
            }

            // 3. Selection Panel (Bottom-Right corner)
            if (SelectedTower != null)
            {
                Rectangle selPanel = new Rectangle(520, 487, 270, 105);
                TextureHelper.DrawFilledRectangle(spriteBatch, selPanel, Color.White * 0.05f);
                DrawRectangleOutline(spriteBatch, selPanel, Color.Cyan * 0.15f, 1);

                // Title
                string name = SelectedTower.Type switch
                {
                    TowerType.Brasier => "Tour Brasier",
                    TowerType.Givre => "Tour Givre",
                    TowerType.Eclair => "Tour Eclair",
                    _ => "Tour"
                };
                spriteBatch.DrawString(font, $"{name} Lvl {SelectedTower.Level}", new Vector2(530, 493), Color.White, 0f, Vector2.Zero, 0.75f, SpriteEffects.None, 0f);

                // Stats
                spriteBatch.DrawString(font, $"Dégâts : {SelectedTower.Damage}", new Vector2(530, 513), Color.LightPink, 0f, Vector2.Zero, 0.65f, SpriteEffects.None, 0f);
                spriteBatch.DrawString(font, $"Portée : {SelectedTower.Range}", new Vector2(530, 528), Color.LightGreen, 0f, Vector2.Zero, 0.65f, SpriteEffects.None, 0f);
                spriteBatch.DrawString(font, $"Cadence : {SelectedTower.FireRate:F1}/s", new Vector2(530, 543), Color.LightBlue, 0f, Vector2.Zero, 0.65f, SpriteEffects.None, 0f);

                // Buttons upgrade & sell
                if (upgradeButton != null)
                    upgradeButton.Draw(spriteBatch, font);
                if (sellButton != null)
                    sellButton.Draw(spriteBatch, font);
            }
            else
            {
                // Hovering tooltip info
                Point mousePt = Mouse.GetState().Position;
                Rectangle shopBrasier = new Rectangle(10, 497, 80, 95);
                Rectangle shopGivre = new Rectangle(95, 497, 80, 95);
                Rectangle shopEclair = new Rectangle(180, 497, 80, 95);

                if (shopBrasier.Contains(mousePt))
                {
                    DrawTooltip(spriteBatch, new Vector2(275, 400), "TOUR DE BRASIER - Coût: 100g", 
                        "Projectile de feu explosif à dégâts élevés.\nAmélioration: Ajoute des dégâts de zone et\nun effet de brûlure progressive (DOT).");
                }
                else if (shopGivre.Contains(mousePt))
                {
                    DrawTooltip(spriteBatch, new Vector2(275, 400), "TOUR DE GIVRE - Coût: 150g", 
                        "Lance des projectiles de givre qui ralentissent.\nRalentissement de base: 30% pendant 2s.\nNiveau 3: Ralentissement de 70% en zone.");
                }
                else if (shopEclair.Contains(mousePt))
                {
                    DrawTooltip(spriteBatch, new Vector2(275, 400), "TOUR D'ÉCLAIR - Coût: 200g", 
                        "Cadence extrême. Projette des arcs d'électricité.\nRebondit sur les cibles proches (1->2->4 cibles).\nNiveau 3: Étourdit brièvement les ennemis.");
                }
            }
        }

        private void DrawShopCard(SpriteBatch spriteBatch, Rectangle rect, TowerType type, string hotkey, string label, int cost)
        {
            bool isSelected = SelectedShopTower == type && SelectedTower == null;
            bool canAfford = resources.CanAfford(cost);

            // Color themes
            Color baseColor = type switch
            {
                TowerType.Brasier => new Color(200, 60, 40),
                TowerType.Givre => new Color(40, 180, 220),
                TowerType.Eclair => new Color(220, 180, 40),
                _ => Color.White
            };

            // card background
            Color bg = isSelected ? baseColor * 0.25f : Color.White * 0.05f;
            Color borderColor = isSelected ? baseColor : Color.White * 0.15f;

            if (!canAfford)
            {
                bg = Color.Black * 0.2f;
                borderColor = Color.White * 0.05f;
            }

            TextureHelper.DrawFilledRectangle(spriteBatch, rect, bg);
            DrawRectangleOutline(spriteBatch, rect, borderColor, isSelected ? 2 : 1);

            // Card details
            Color textCol = canAfford ? Color.White : Color.White * 0.3f;
            
            // Hotkey [key]
            spriteBatch.DrawString(font, $"[{hotkey}]", new Vector2(rect.X + 5, rect.Y + 4), Color.Yellow * 0.8f, 0f, Vector2.Zero, 0.6f, SpriteEffects.None, 0f);

            // Label
            Vector2 labelSize = font.MeasureString(label) * 0.65f;
            spriteBatch.DrawString(font, label, new Vector2(rect.X + (rect.Width - labelSize.X) / 2f, rect.Y + 28), textCol, 0f, Vector2.Zero, 0.65f, SpriteEffects.None, 0f);

            // Cost
            string costText = $"{cost} g";
            Vector2 costSize = font.MeasureString(costText) * 0.65f;
            spriteBatch.DrawString(font, costText, new Vector2(rect.X + (rect.Width - costSize.X) / 2f, rect.Y + 68), canAfford ? Color.Gold : Color.Red * 0.6f, 0f, Vector2.Zero, 0.65f, SpriteEffects.None, 0f);
        }

        private void DrawTooltip(SpriteBatch spriteBatch, Vector2 position, string title, string body)
        {
            Rectangle box = new Rectangle((int)position.X, (int)position.Y, 235, 75);
            TextureHelper.DrawFilledRectangle(spriteBatch, box, Color.Black * 0.7f);
            DrawRectangleOutline(spriteBatch, box, Color.Cyan * 0.25f, 1);

            spriteBatch.DrawString(font, title, position + new Vector2(10, 8), Color.Cyan, 0f, Vector2.Zero, 0.65f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, body, position + new Vector2(10, 28), Color.White * 0.8f, 0f, Vector2.Zero, 0.55f, SpriteEffects.None, 0f);
        }

        #endregion

        #region Drawing Helpers

        private void DrawTranslucentOverlay(SpriteBatch spriteBatch, Color color)
        {
            TextureHelper.DrawFilledRectangle(spriteBatch, new Rectangle(0, 0, 800, 600), color);
        }

        private void DrawRectangleOutline(SpriteBatch spriteBatch, Rectangle rect, Color color, int thickness)
        {
            // Top, Bottom, Left, Right
            TextureHelper.DrawFilledRectangle(spriteBatch, new Rectangle(rect.X, rect.Y, rect.Width, thickness), color);
            TextureHelper.DrawFilledRectangle(spriteBatch, new Rectangle(rect.X, rect.Y + rect.Height - thickness, rect.Width, thickness), color);
            TextureHelper.DrawFilledRectangle(spriteBatch, new Rectangle(rect.X, rect.Y, thickness, rect.Height), color);
            TextureHelper.DrawFilledRectangle(spriteBatch, new Rectangle(rect.X + rect.Width - thickness, rect.Y, thickness, rect.Height), color);
        }

        #endregion
    }
}
