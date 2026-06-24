using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace CrystalSiege.Utils
{
    /// <summary>
    /// Advanced graphics renderer for 3D tower defense visual assets.
    /// Draws low-poly procedural meshes using basic lighting.
    /// </summary>
    public static class GraphicsRenderer
    {
        #region Tower 3D Rendering

        /// <summary>
        /// Renders a 3D tower based on its element, level, and animation timers.
        /// </summary>
        public static void DrawTower3D(GraphicsDevice graphicsDevice, BasicEffect effect, 
            Vector3 position, int towerType, int level, float totalSeconds)
        {
            // Set lighting
            effect.LightingEnabled = true;
            effect.DirectionalLight0.Enabled = true;
            effect.DirectionalLight0.Direction = new Vector3(-1, -1.5f, -1);
            effect.DirectionalLight0.DiffuseColor = new Vector3(0.9f, 0.9f, 0.9f);
            effect.DirectionalLight0.SpecularColor = new Vector3(0.3f, 0.3f, 0.3f);
            effect.AmbientLightColor = new Vector3(0.4f, 0.4f, 0.4f);

            switch (towerType)
            {
                case 0: // Brasier (Fire)
                    DrawBrasierTower(graphicsDevice, effect, position, level, totalSeconds);
                    break;
                case 1: // Givre (Frost)
                    DrawGivreTower(graphicsDevice, effect, position, level, totalSeconds);
                    break;
                case 2: // Éclair (Lightning)
                    DrawEclairTower(graphicsDevice, effect, position, level, totalSeconds);
                    break;
            }
        }

        private static void DrawBrasierTower(GraphicsDevice graphicsDevice, BasicEffect effect, 
            Vector3 position, int level, float totalSeconds)
        {
            // Base: Reddish-brown stone cylinder
            Geometry3D.DrawCylinder(graphicsDevice, effect, position, new Vector3(20, 4, 20), new Color(90, 40, 30));

            // Main column: Brick red cylinder rising up
            float colHeight = 20 + level * 2;
            Geometry3D.DrawCylinder(graphicsDevice, effect, position + new Vector3(0, 2, 0), new Vector3(10, colHeight, 10), new Color(130, 60, 45));

            // Capital: Dark band at top
            Geometry3D.DrawCylinder(graphicsDevice, effect, position + new Vector3(0, 2 + colHeight, 0), new Vector3(12, 3, 12), new Color(50, 25, 20));

            // Floating Core (rotating Fire crystal)
            float floatOffset = (float)Math.Sin(totalSeconds * 3f) * 2f;
            Vector3 corePos = position + new Vector3(0, 2 + colHeight + 8f + floatOffset, 0);
            
            // Diamant (Octahedron)
            float coreScale = 6f + level * 1.5f;
            Geometry3D.DrawOctahedron(graphicsDevice, effect, corePos, new Vector3(coreScale, coreScale * 1.5f, coreScale), Color.Red, totalSeconds * 2f);

            // Level enhancements
            if (level >= 2)
            {
                // Orbiting ring or boxes
                float radius = 10f;
                float angle = totalSeconds * 3f;
                Vector3 orbitPos1 = corePos + new Vector3((float)Math.Cos(angle) * radius, 0, (float)Math.Sin(angle) * radius);
                Vector3 orbitPos2 = corePos + new Vector3((float)Math.Cos(angle + MathHelper.Pi) * radius, 0, (float)Math.Sin(angle + MathHelper.Pi) * radius);
                
                Geometry3D.DrawCube(graphicsDevice, effect, orbitPos1, new Vector3(3, 3, 3), Color.OrangeRed, totalSeconds);
                Geometry3D.DrawCube(graphicsDevice, effect, orbitPos2, new Vector3(3, 3, 3), Color.OrangeRed, totalSeconds);
            }
            if (level >= 3)
            {
                // Extra orbiting fire crystals vertically offset
                float radius = 12f;
                float angle = -totalSeconds * 4f;
                Vector3 orbitPos3 = corePos + new Vector3((float)Math.Cos(angle) * radius, 4f, (float)Math.Sin(angle) * radius);
                Vector3 orbitPos4 = corePos + new Vector3((float)Math.Cos(angle + MathHelper.Pi) * radius, -4f, (float)Math.Sin(angle + MathHelper.Pi) * radius);

                Geometry3D.DrawOctahedron(graphicsDevice, effect, orbitPos3, new Vector3(2f, 4f, 2f), Color.Yellow, totalSeconds);
                Geometry3D.DrawOctahedron(graphicsDevice, effect, orbitPos4, new Vector3(2f, 4f, 2f), Color.Yellow, totalSeconds);
            }
        }

        private static void DrawGivreTower(GraphicsDevice graphicsDevice, BasicEffect effect, 
            Vector3 position, int level, float totalSeconds)
        {
            // Base: Hexagonal light-blue stone (cylinder with 6 segments)
            // Geometry3D cylinder has 16 segments by default, but we can scale a cylinder to look circular
            Geometry3D.DrawCylinder(graphicsDevice, effect, position, new Vector3(20, 4, 20), new Color(50, 100, 140));

            // Main column: Frosty ice spire (cone pointing up)
            float colHeight = 22 + level * 2;
            Geometry3D.DrawCone(graphicsDevice, effect, position + new Vector3(0, 2, 0), new Vector3(10, colHeight, 10), new Color(130, 200, 240));

            // Floating Givre Diamond
            float floatOffset = (float)Math.Sin(totalSeconds * 2f + 1f) * 1.5f;
            Vector3 corePos = position + new Vector3(0, 2 + colHeight + 5f + floatOffset, 0);

            float coreScale = 5f + level * 1.5f;
            Geometry3D.DrawOctahedron(graphicsDevice, effect, corePos, new Vector3(coreScale, coreScale * 2f, coreScale), Color.Cyan, totalSeconds * 1.5f);

            // Level enhancements
            if (level >= 2)
            {
                // Small icicles around base
                for (int i = 0; i < 4; i++)
                {
                    float angle = i * MathHelper.PiOver2 + totalSeconds * 0.5f;
                    Vector3 iciclePos = position + new Vector3((float)Math.Cos(angle) * 12f, 2f, (float)Math.Sin(angle) * 12f);
                    Geometry3D.DrawCone(graphicsDevice, effect, iciclePos, new Vector3(2.5f, 6f, 2.5f), Color.White);
                }
            }
            if (level >= 3)
            {
                // A frosty cylinder ring around the core
                // We draw it as 8 small segments
                float ringRadius = 11f;
                int segments = 8;
                for (int i = 0; i < segments; i++)
                {
                    float angle = (float)i / segments * MathHelper.TwoPi + totalSeconds * 2f;
                    Vector3 ringPartPos = corePos + new Vector3((float)Math.Cos(angle) * ringRadius, 0, (float)Math.Sin(angle) * ringRadius);
                    Geometry3D.DrawCube(graphicsDevice, effect, ringPartPos, new Vector3(2.5f, 1f, 2.5f), Color.DeepSkyBlue);
                }
            }
        }

        private static void DrawEclairTower(GraphicsDevice graphicsDevice, BasicEffect effect, 
            Vector3 position, int level, float totalSeconds)
        {
            // Base: Metal copper plate
            Geometry3D.DrawCylinder(graphicsDevice, effect, position, new Vector3(18, 4, 18), new Color(140, 110, 50));

            // Main column: Tech metallic rod
            float colHeight = 25 + level * 2;
            Geometry3D.DrawCylinder(graphicsDevice, effect, position + new Vector3(0, 2, 0), new Vector3(6, colHeight, 6), new Color(60, 70, 80));

            // Metallic rings along the rod
            Geometry3D.DrawCylinder(graphicsDevice, effect, position + new Vector3(0, 2 + colHeight * 0.4f, 0), new Vector3(8, 2, 8), Color.Gold);
            Geometry3D.DrawCylinder(graphicsDevice, effect, position + new Vector3(0, 2 + colHeight * 0.8f, 0), new Vector3(8, 2, 8), Color.Gold);

            // Floating Sphere core (gyro-spark)
            float floatOffset = (float)Math.Sin(totalSeconds * 4f) * 1f;
            Vector3 corePos = position + new Vector3(0, 2 + colHeight + 4f + floatOffset, 0);

            float sphereRadius = 4f + level * 1f;
            Geometry3D.DrawSphere(graphicsDevice, effect, corePos, sphereRadius, Color.Yellow);

            // Orbiting gyroscope ring
            float ringRadius = sphereRadius + 4f;
            int ringSegments = 6;
            for (int i = 0; i < ringSegments; i++)
            {
                float angle = (float)i / ringSegments * MathHelper.TwoPi + totalSeconds * 4f;
                // Rotate the ring in 3D
                Vector3 ringPartPos = corePos + new Vector3((float)Math.Cos(angle) * ringRadius, (float)Math.Sin(angle) * 3f, (float)Math.Sin(angle) * ringRadius);
                Geometry3D.DrawCube(graphicsDevice, effect, ringPartPos, new Vector3(1.5f, 1.5f, 1.5f), Color.Gold);
            }

            // Level 3 Sparks
            if (level >= 3)
            {
                // We'll draw small spark points or quick spheres around it
                Random rand = new Random((int)(totalSeconds * 10f));
                for (int i = 0; i < 3; i++)
                {
                    Vector3 sparkPos = corePos + new Vector3(
                        (float)(rand.NextDouble() * 2 - 1) * 8f,
                        (float)(rand.NextDouble() * 2 - 1) * 8f,
                        (float)(rand.NextDouble() * 2 - 1) * 8f
                    );
                    Geometry3D.DrawSphere(graphicsDevice, effect, sparkPos, 1.0f, Color.White);
                }
            }
        }

        #endregion

        #region Enemy 3D Rendering

        /// <summary>
        /// Renders a 3D monster according to its class type.
        /// </summary>
        public static void DrawMonster3D(GraphicsDevice graphicsDevice, BasicEffect effect, 
            Vector3 position, int enemyType, float totalSeconds, bool isSlowed, bool isBurned, bool isStunned)
        {
            effect.LightingEnabled = true;

            // Base color depending on effects
            Color effectColor = Color.White;
            if (isSlowed) effectColor = Color.Cyan;
            if (isBurned) effectColor = Color.Red;
            if (isStunned) effectColor = Color.Yellow;

            switch (enemyType)
            {
                case 0: // Runner
                    DrawRunner(graphicsDevice, effect, position, totalSeconds, effectColor);
                    break;
                case 1: // Warrior
                    DrawWarrior(graphicsDevice, effect, position, totalSeconds, effectColor);
                    break;
                case 2: // Golem
                    DrawGolem(graphicsDevice, effect, position, totalSeconds, effectColor);
                    break;
                case 3: // Boss
                    DrawBoss(graphicsDevice, effect, position, totalSeconds, effectColor);
                    break;
            }

            // Draw status aura rings
            if (isSlowed)
            {
                Draw3DCircleOutline(graphicsDevice, effect, position + new Vector3(0, 1, 0), 12f, Color.Cyan * 0.5f);
            }
            if (isBurned)
            {
                // Render small fiery cubes floating up
                Random r = new Random((int)(totalSeconds * 5));
                Vector3 firePos = position + new Vector3((float)(r.NextDouble() * 2 - 1) * 6, 8 + (float)r.NextDouble() * 5, (float)(r.NextDouble() * 2 - 1) * 6);
                Geometry3D.DrawCube(graphicsDevice, effect, firePos, new Vector3(2, 2, 2), Color.Orange);
            }
        }

        private static void DrawRunner(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, float totalSeconds, Color effectColor)
        {
            // Fast imp-like runner with a low body and bright eyes.
            Color c = (effectColor == Color.White) ? new Color(95, 95, 210) : effectColor;
            
            // Body sphere (hops while running)
            float hop = Math.Abs((float)Math.Sin(totalSeconds * 8f)) * 4f;
            Vector3 bodyPos = position + new Vector3(0, 5 + hop, 0);
            Geometry3D.DrawSphere(graphicsDevice, effect, bodyPos, 6f, c);
            Geometry3D.DrawSphere(graphicsDevice, effect, bodyPos + new Vector3(0, -1, -5), 3.2f, new Color(60, 55, 150));

            // Horns/Spikes
            Geometry3D.DrawCone(graphicsDevice, effect, bodyPos + new Vector3(-3, 4, 2), new Vector3(1.5f, 4f, 1.5f), Color.White);
            Geometry3D.DrawCone(graphicsDevice, effect, bodyPos + new Vector3(3, 4, 2), new Vector3(1.5f, 4f, 1.5f), Color.White);

            // Eyes and quick feet
            Geometry3D.DrawSphere(graphicsDevice, effect, bodyPos + new Vector3(-2.2f, 1.2f, -5.4f), 0.9f, Color.Yellow);
            Geometry3D.DrawSphere(graphicsDevice, effect, bodyPos + new Vector3(2.2f, 1.2f, -5.4f), 0.9f, Color.Yellow);
            float stride = (float)Math.Sin(totalSeconds * 12f) * 2f;
            Geometry3D.DrawCube(graphicsDevice, effect, position + new Vector3(-4, 1, stride), new Vector3(3, 2, 5), new Color(45, 45, 100), 0.35f);
            Geometry3D.DrawCube(graphicsDevice, effect, position + new Vector3(4, 1, -stride), new Vector3(3, 2, 5), new Color(45, 45, 100), -0.35f);
        }

        private static void DrawWarrior(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, float totalSeconds, Color effectColor)
        {
            // Armored warrior with a squat torso, helmet, and shield plates.
            Color c = (effectColor == Color.White) ? new Color(68, 150, 78) : effectColor;

            float hover = (float)Math.Sin(totalSeconds * 4f) * 1f;
            Vector3 bodyPos = position + new Vector3(0, 8 + hover, 0);

            Geometry3D.DrawCube(graphicsDevice, effect, bodyPos, new Vector3(13, 12, 11), c, totalSeconds * 0.25f);
            Geometry3D.DrawCube(graphicsDevice, effect, bodyPos + new Vector3(0, 8, -1), new Vector3(8, 6, 8), new Color(45, 75, 50), totalSeconds * 0.25f);
            Geometry3D.DrawCube(graphicsDevice, effect, bodyPos + new Vector3(0, 12, -2), new Vector3(10, 2, 10), Color.DarkSlateGray, totalSeconds * 0.25f);

            // Floating shoulders/shields
            Vector3 leftShield = bodyPos + new Vector3(-9, 0, 0);
            Vector3 rightShield = bodyPos + new Vector3(9, 0, 0);
            Geometry3D.DrawCube(graphicsDevice, effect, leftShield, new Vector3(3, 9, 8), Color.DarkGray, totalSeconds * 0.4f);
            Geometry3D.DrawCube(graphicsDevice, effect, rightShield, new Vector3(3, 9, 8), Color.DarkGray, totalSeconds * 0.4f);
            Geometry3D.DrawSphere(graphicsDevice, effect, bodyPos + new Vector3(-2.5f, 8.5f, -5.2f), 0.9f, Color.Orange);
            Geometry3D.DrawSphere(graphicsDevice, effect, bodyPos + new Vector3(2.5f, 8.5f, -5.2f), 0.9f, Color.Orange);
        }

        private static void DrawGolem(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, float totalSeconds, Color effectColor)
        {
            // Giant slow stone golem: Gray textured blocks
            Color c = (effectColor == Color.White) ? new Color(110, 110, 100) : effectColor;

            Vector3 bodyPos = position + new Vector3(0, 12, 0);

            // Large Torso with mossy cap
            Geometry3D.DrawCube(graphicsDevice, effect, bodyPos, new Vector3(20, 18, 20), c);
            Geometry3D.DrawCube(graphicsDevice, effect, bodyPos + new Vector3(0, 9.5f, -1), new Vector3(17, 2, 17), new Color(55, 95, 58));

            // Stone head
            Geometry3D.DrawCube(graphicsDevice, effect, bodyPos + new Vector3(0, 11, 0), new Vector3(8, 8, 8), new Color(140, 140, 130));
            Geometry3D.DrawSphere(graphicsDevice, effect, bodyPos + new Vector3(-2.3f, 12f, -4.2f), 0.9f, Color.LightCyan);
            Geometry3D.DrawSphere(graphicsDevice, effect, bodyPos + new Vector3(2.3f, 12f, -4.2f), 0.9f, Color.LightCyan);

            // Stone arms (heavy hanging blocks)
            float swing = (float)Math.Sin(totalSeconds * 2f) * 4f;
            Geometry3D.DrawCube(graphicsDevice, effect, bodyPos + new Vector3(-13, -3 + swing, 0), new Vector3(6, 12, 6), new Color(90, 90, 85));
            Geometry3D.DrawCube(graphicsDevice, effect, bodyPos + new Vector3(13, -3 - swing, 0), new Vector3(6, 12, 6), new Color(90, 90, 85));
        }

        private static void DrawBoss(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, float totalSeconds, Color effectColor)
        {
            // Giant glowing elements: Gold and purple octahedrons
            Color c1 = (effectColor == Color.White) ? Color.Gold : effectColor;
            Color c2 = (effectColor == Color.White) ? Color.Purple : effectColor;

            float bounce = (float)Math.Sin(totalSeconds * 2f) * 3f;
            Vector3 bodyPos = position + new Vector3(0, 18 + bounce, 0);

            // Core giant octahedron
            Geometry3D.DrawOctahedron(graphicsDevice, effect, bodyPos, new Vector3(18, 28, 18), c1, totalSeconds);
            Geometry3D.DrawSphere(graphicsDevice, effect, bodyPos + new Vector3(0, 0, -7), 5f, new Color(120, 35, 160));
            Draw3DCircleOutline(graphicsDevice, effect, position + new Vector3(0, 1.5f, 0), 24f, Color.Gold * 0.35f);

            // Orbiting crystals
            float radius = 18f;
            for (int i = 0; i < 4; i++)
            {
                float angle = i * MathHelper.PiOver2 + totalSeconds * 1.5f;
                Vector3 crystalPos = bodyPos + new Vector3((float)Math.Cos(angle) * radius, (float)Math.Sin(angle) * 3f, (float)Math.Sin(angle) * radius);
                Geometry3D.DrawOctahedron(graphicsDevice, effect, crystalPos, new Vector3(4, 8, 4), c2, totalSeconds * 2f);
            }
        }

        #endregion

        #region Environment 3D Rendering

        /// <summary>
        /// Draws subtle meadow color breaks so the ground does not read as one flat slab.
        /// </summary>
        public static void DrawGroundDetail3D(GraphicsDevice graphicsDevice, BasicEffect effect, int mapWidth, int mapHeight)
        {
            effect.LightingEnabled = true;

            for (int x = 70; x < mapWidth; x += 130)
            {
                for (int z = 55; z < mapHeight; z += 95)
                {
                    int seed = x * 31 + z * 17;
                    float offsetX = ((seed % 37) - 18) * 0.7f;
                    float offsetZ = (((seed / 7) % 31) - 15) * 0.7f;
                    float width = 58f + (seed % 29);
                    float depth = 36f + ((seed / 3) % 24);
                    Color color = (seed % 2 == 0)
                        ? new Color(48, 96, 55)
                        : new Color(32, 68, 44);

                    Geometry3D.DrawCube(
                        graphicsDevice,
                        effect,
                        new Vector3(x + offsetX, 0.05f, z + offsetZ),
                        new Vector3(width, 0.12f, depth),
                        color * 0.68f,
                        (seed % 9) * 0.12f
                    );
                }
            }
        }

        /// <summary>
        /// Draws a small clump of low-poly grass blades.
        /// </summary>
        public static void DrawGrassPatch3D(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, int seed)
        {
            effect.LightingEnabled = true;
            Random rand = new Random(seed);
            int bladeCount = 5 + rand.Next(5);

            for (int i = 0; i < bladeCount; i++)
            {
                float angle = (float)rand.NextDouble() * MathHelper.TwoPi;
                float radius = 2f + (float)rand.NextDouble() * 7f;
                Vector3 bladePos = position + new Vector3((float)Math.Cos(angle) * radius, 0.15f, (float)Math.Sin(angle) * radius);
                float height = 5f + (float)rand.NextDouble() * 7f;
                float lean = ((float)rand.NextDouble() - 0.5f) * 0.65f;
                Color bladeColor = Color.Lerp(new Color(54, 116, 50), new Color(95, 158, 72), (float)rand.NextDouble());

                Geometry3D.DrawCone(
                    graphicsDevice,
                    effect,
                    bladePos,
                    new Vector3(1.4f, height, 1.4f),
                    bladeColor,
                    angle + lean
                );
            }
        }

        /// <summary>
        /// Draws a 3D low-poly tree.
        /// </summary>
        public static void DrawTree3D(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position)
        {
            effect.LightingEnabled = true;

            // Trunk: Brown cylinder
            Geometry3D.DrawCylinder(graphicsDevice, effect, position, new Vector3(5, 14, 5), new Color(105, 67, 32));
            Geometry3D.DrawCylinder(graphicsDevice, effect, position + new Vector3(0, 1, 0), new Vector3(6, 4, 6), new Color(78, 52, 28));

            // Foliage: layered cones plus side clumps to avoid identical pine silhouettes.
            Geometry3D.DrawCone(graphicsDevice, effect, position + new Vector3(0, 7, 0), new Vector3(22, 13, 22), new Color(28, 96, 42));
            Geometry3D.DrawCone(graphicsDevice, effect, position + new Vector3(-4, 12, 2), new Vector3(18, 12, 18), new Color(42, 122, 55), 0.4f);
            Geometry3D.DrawCone(graphicsDevice, effect, position + new Vector3(4, 16, -2), new Vector3(14, 10, 14), new Color(54, 148, 68), -0.25f);
            Geometry3D.DrawSphere(graphicsDevice, effect, position + new Vector3(-8, 13, 1), 6f, new Color(35, 116, 48));
            Geometry3D.DrawSphere(graphicsDevice, effect, position + new Vector3(7, 11, -3), 5f, new Color(48, 135, 58));
        }

        /// <summary>
        /// Draws a 3D low-poly rock.
        /// </summary>
        public static void DrawRock3D(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, int seed)
        {
            effect.LightingEnabled = true;
            Random rand = new Random(seed);

            // Assemble 2 intersecting skewed gray boxes
            Vector3 scale1 = new Vector3(10 + rand.Next(5), 8 + rand.Next(4), 10 + rand.Next(5));
            Vector3 scale2 = new Vector3(8 + rand.Next(4), 6 + rand.Next(3), 8 + rand.Next(4));

            Vector3 pos1 = position + new Vector3(0, scale1.Y / 2f, 0);
            Vector3 pos2 = position + new Vector3(rand.Next(-2, 3), scale2.Y / 2f, rand.Next(-2, 3));

            Color color = new Color(110 + rand.Next(20), 110 + rand.Next(20), 105 + rand.Next(20));

            Geometry3D.DrawCube(graphicsDevice, effect, pos1, scale1, color, (float)rand.NextDouble() * MathHelper.TwoPi);
            Geometry3D.DrawCube(graphicsDevice, effect, pos2, scale2, color * 0.9f, (float)rand.NextDouble() * MathHelper.TwoPi);
        }

        /// <summary>
        /// Draws a 3D central Crystal to be protected.
        /// </summary>
        public static void DrawCrystal3D(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, float totalSeconds)
        {
            effect.LightingEnabled = true;

            // Pedestal: Stone pillars
            Color stoneColor = new Color(75, 75, 75);
            Geometry3D.DrawCylinder(graphicsDevice, effect, position, new Vector3(25, 4, 25), stoneColor);

            // Three surrounding obelisks (cubes scaled tall and rotated)
            for (int i = 0; i < 3; i++)
            {
                float angle = i * MathHelper.TwoPi / 3f;
                Vector3 pillarPos = position + new Vector3((float)Math.Cos(angle) * 16f, 0, (float)Math.Sin(angle) * 16f);
                Geometry3D.DrawCylinder(graphicsDevice, effect, pillarPos, new Vector3(3, 20, 3), stoneColor);
                Geometry3D.DrawCone(graphicsDevice, effect, pillarPos + new Vector3(0, 20, 0), new Vector3(4, 4, 4), new Color(100, 100, 100));
            }

            // Main crystal floating in center
            float hover = (float)Math.Sin(totalSeconds * 2.5f) * 3f;
            Vector3 crystalPos = position + new Vector3(0, 16f + hover, 0);

            // Giant Blue Octahedron (Crystal)
            Geometry3D.DrawOctahedron(graphicsDevice, effect, crystalPos, new Vector3(14, 26, 14), new Color(80, 160, 255), totalSeconds * 0.8f);

            // Small orbital shield rings
            float radius = 22f;
            float rot = -totalSeconds * 1.5f;
            Vector3 ringPos1 = crystalPos + new Vector3((float)Math.Cos(rot) * radius, 0, (float)Math.Sin(rot) * radius);
            Vector3 ringPos2 = crystalPos + new Vector3((float)Math.Cos(rot + MathHelper.Pi) * radius, 0, (float)Math.Sin(rot + MathHelper.Pi) * radius);
            
            Geometry3D.DrawOctahedron(graphicsDevice, effect, ringPos1, new Vector3(2.5f, 5f, 2.5f), Color.Cyan, totalSeconds * 2f);
            Geometry3D.DrawOctahedron(graphicsDevice, effect, ringPos2, new Vector3(2.5f, 5f, 2.5f), Color.Cyan, totalSeconds * 2f);
        }

        #endregion

        #region Helper 3D Visual Effects

        /// <summary>
        /// Draws a lightning beam in 3D using line segments.
        /// </summary>
        public static void Draw3DLightningBeam(GraphicsDevice graphicsDevice, BasicEffect effect, 
            Vector3 start, Vector3 end, Color color, float totalSeconds)
        {
            effect.LightingEnabled = false;

            int segments = 8;
            Vector3 direction = end - start;
            float length = direction.Length();
            Vector3 step = direction / segments;

            // Seed based on elapsed time to make it jitter
            Random rand = new Random((int)(totalSeconds * 25f));

            VertexPositionColor[] vertices = new VertexPositionColor[segments * 2];
            Vector3 lastPos = start;

            for (int i = 1; i <= segments; i++)
            {
                Vector3 targetPos = start + step * i;
                
                // Add jitter perpendicular to direction
                if (i < segments)
                {
                    Vector3 perp = Vector3.Cross(direction, Vector3.Up);
                    if (perp.LengthSquared() < 0.001f)
                        perp = Vector3.Cross(direction, Vector3.Forward);
                    
                    perp.Normalize();
                    Vector3 perp2 = Vector3.Cross(direction, perp);
                    perp2.Normalize();

                    float jitterAmt = length * 0.05f;
                    targetPos += perp * (float)(rand.NextDouble() * 2 - 1) * jitterAmt;
                    targetPos += perp2 * (float)(rand.NextDouble() * 2 - 1) * jitterAmt;
                }

                vertices[(i - 1) * 2] = new VertexPositionColor(lastPos, color);
                vertices[(i - 1) * 2 + 1] = new VertexPositionColor(targetPos, color);
                
                lastPos = targetPos;
            }

            effect.World = Matrix.Identity;
            foreach (var pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                graphicsDevice.DrawUserPrimitives(PrimitiveType.LineList, vertices, 0, segments);
            }
        }

        /// <summary>
        /// Draws a 3D circle outline flat on the ground plane (Y = constant).
        /// </summary>
        public static void Draw3DCircleOutline(GraphicsDevice graphicsDevice, BasicEffect effect, 
            Vector3 center, float radius, Color color)
        {
            int segments = 40;
            VertexPositionColor[] vertices = new VertexPositionColor[segments + 1];
            for (int i = 0; i <= segments; i++)
            {
                float angle = (float)i / segments * MathHelper.TwoPi;
                float x = (float)Math.Cos(angle) * radius;
                float z = (float)Math.Sin(angle) * radius;
                vertices[i] = new VertexPositionColor(new Vector3(center.X + x, center.Y, center.Z + z), color);
            }

            effect.World = Matrix.Identity;
            bool lighting = effect.LightingEnabled;
            effect.LightingEnabled = false;

            foreach (var pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                graphicsDevice.DrawUserPrimitives(PrimitiveType.LineStrip, vertices, 0, segments);
            }

            effect.LightingEnabled = lighting;
        }

        #endregion

        #region Screen Projection Utilities

        /// <summary>
        /// Projects a 3D position into 2D Screen Space.
        /// Useful for billboarding health bars and floating numbers.
        /// </summary>
        public static Vector2 ProjectToScreen(GraphicsDevice graphicsDevice, Vector3 position3D, Matrix projection, Matrix view)
        {
            Vector3 screenCoords = graphicsDevice.Viewport.Project(position3D, projection, view, Matrix.Identity);
            return new Vector2(screenCoords.X, screenCoords.Y);
        }

        #endregion
    }
}
