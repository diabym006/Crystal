using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CrystalSiege.Entities;
using System;
using System.Collections.Generic;

namespace CrystalSiege.Managers
{
    /// <summary>
    /// Manages all environmental objects on the game map (trees, rocks, decorations).
    /// </summary>
    public class EnvironmentManager
    {
        private List<EnvironmentObject> objects;
        private Random random;

        public EnvironmentManager()
        {
            objects = new List<EnvironmentObject>();
            random = new Random();
        }

        /// <summary>
        /// Initialize the environment with decorative objects.
        /// </summary>
        public void Initialize(int mapWidth, int mapHeight)
        {
            // Add trees around the map
            int treeCount = 14;
            for (int i = 0; i < treeCount; i++)
            {
                Vector2 pos = GetRandomPosition(mapWidth, mapHeight, 50, 50);
                objects.Add(new EnvironmentObject(pos, EnvironmentType.Tree, true));
            }

            // Add rocks scattered around
            int rockCount = 8;
            for (int i = 0; i < rockCount; i++)
            {
                Vector2 pos = GetRandomPosition(mapWidth, mapHeight, 50, 50);
                objects.Add(new EnvironmentObject(pos, EnvironmentType.Rock, true));
            }

            // Add grass patches for detail
            int grassCount = 42;
            for (int i = 0; i < grassCount; i++)
            {
                Vector2 pos = GetRandomPosition(mapWidth, mapHeight, 30, 30);
                objects.Add(new EnvironmentObject(pos, EnvironmentType.Grass, false));
            }
        }

        private Vector2 GetRandomPosition(int mapWidth, int mapHeight, int minX, int minY)
        {
            int x = random.Next(minX, mapWidth - minX);
            int y = random.Next(minY, mapHeight - minY);
            return new Vector2(x, y);
        }

        public void AddObject(EnvironmentObject obj)
        {
            objects.Add(obj);
        }

        public List<EnvironmentObject> GetObjects()
        {
            return objects;
        }

        public bool IsPositionBlocked(Vector2 position, int radius = 20)
        {
            foreach (var obj in objects)
            {
                if (obj.IsCollidingWith(position, radius))
                    return true;
            }
            return false;
        }

        public void Update(GameTime gameTime)
        {
            // Can add animation or other updates here
        }

        public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
        {
            foreach (var obj in objects)
            {
                obj.Draw(spriteBatch, graphicsDevice);
            }
        }
    }
}
