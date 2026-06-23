using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CrystalSiege.Utils;

namespace CrystalSiege.Entities
{
    /// <summary>
    /// Represents environmental decoration objects like trees and rocks.
    /// </summary>
    public class EnvironmentObject
    {
        public Vector2 Position { get; set; }
        public EnvironmentType Type { get; set; }
        public bool BlocksPlacement { get; set; }

        public EnvironmentObject(Vector2 position, EnvironmentType type, bool blocksPlacement = true)
        {
            Position = position;
            Type = type;
            BlocksPlacement = blocksPlacement;
        }

                public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
        {
            // Rendered directly in 3D in GameMain
        }

        public bool IsCollidingWith(Vector2 position, int radius = 20)
        {
            if (!BlocksPlacement) return false;

            float distance = Vector2.Distance(Position, position);
            return distance < radius + 15;
        }
    }

    public enum EnvironmentType
    {
        Tree,
        Rock,
        Grass
    }
}
