using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CrystalSiege.Utils;

namespace CrystalSiege.Entities
{
    /// <summary>
    /// Represents the crystal that must be protected from enemies.
    /// </summary>
    public class Crystal
    {
        public Vector2 Position { get; set; }
        public float Health { get; set; }
        public float MaxHealth { get; set; }
        public bool IsDestroyed { get; set; }

        public Crystal(Vector2 position)
        {
            Position = position;
            MaxHealth = 100f;
            Health = MaxHealth;
            IsDestroyed = false;
        }

        public void TakeDamage(float damage)
        {
            Health -= damage;
            if (Health <= 0)
            {
                Health = 0;
                IsDestroyed = true;
            }
        }

        public void Update(GameTime gameTime)
        {
            // Crystal logic if needed
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // Rendered directly in 3D in GameMain
        }
    }
}
