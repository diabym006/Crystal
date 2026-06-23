using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CrystalSiege.Utils;
using System;

namespace CrystalSiege.Entities
{
    /// <summary>
    /// Represents an elemental tower in the game that can be placed on the map to attack enemies.
    /// </summary>
    public class Tower
    {
        public int Id { get; set; }
        public Vector2 Position { get; set; }
        public int Range { get; set; }
        public float FireRate { get; set; }
        public int Damage { get; set; }
        public int Cost { get; set; }
        public int Level { get; set; }
        public TowerType Type { get; set; }

        private float timeSinceLastShot = 0f;

        public Tower(int id, Vector2 position, TowerType type)
        {
            Id = id;
            Position = position;
            Type = type;
            Level = 1;
            InitializeByType();
        }

        private void InitializeByType()
        {
            switch (Type)
            {
                case TowerType.Brasier: // Fire (high damage, slow, splash/burn)
                    Range = 140;
                    FireRate = 0.8f;
                    Damage = 25;
                    Cost = 100;
                    break;
                case TowerType.Givre: // Frost (medium damage, slow area)
                    Range = 120;
                    FireRate = 1.0f;
                    Damage = 12;
                    Cost = 150;
                    break;
                case TowerType.Eclair: // Lightning (fast, chain lightning)
                    Range = 170;
                    FireRate = 2.0f;
                    Damage = 7;
                    Cost = 200;
                    break;
            }
        }

        public void Upgrade()
        {
            Level++;
            Range = (int)(Range * 1.12f);
            Damage = (int)(Damage * 1.25f);
            FireRate *= 1.1f;
        }

        public int GetUpgradeCost()
        {
            return (int)(Cost * Level * 0.6f);
        }

        public int GetSellValue()
        {
            // Cumulative cost spent on the tower
            int totalCost = Cost;
            for (int i = 1; i < Level; i++)
            {
                totalCost += (int)(Cost * i * 0.6f);
            }
            return (int)(totalCost * 0.7f); // 70% refund
        }

        public void Update(GameTime gameTime)
        {
            timeSinceLastShot += (float)gameTime.ElapsedGameTime.TotalSeconds;
        }

        public bool CanShoot()
        {
            return timeSinceLastShot >= (1f / FireRate);
        }

        public void ResetFireTimer()
        {
            timeSinceLastShot = 0f;
        }

        public void Draw3D(GraphicsDevice graphicsDevice, BasicEffect effect, float totalSeconds)
        {
            Vector3 pos3D = new Vector3(Position.X, 0, Position.Y);
            GraphicsRenderer.DrawTower3D(graphicsDevice, effect, pos3D, (int)Type, Level, totalSeconds);
        }
    }

    public enum TowerType
    {
        Brasier, // Fire
        Givre,   // Frost
        Eclair   // Lightning
    }
}
