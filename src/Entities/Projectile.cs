using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CrystalSiege.Utils;
using System;

namespace CrystalSiege.Entities
{
    /// <summary>
    /// Represents a 3D projectile fired by a tower.
    /// </summary>
    public class Projectile
    {
        public int Id { get; set; }
        public Vector3 Position { get; set; }
        public Vector3 Velocity { get; set; }
        public float Damage { get; set; }
        public bool IsActive { get; set; }
        public float MaxDistance { get; set; }
        public float TraveledDistance { get; set; }
        public ProjectileType Type { get; set; }
        public int Level { get; set; }

        public Projectile(int id, Vector3 startPosition, Vector3 targetPosition, float speed, float damage, ProjectileType type, int level = 1)
        {
            Id = id;
            Position = startPosition;
            Damage = damage;
            Type = type;
            Level = level;
            IsActive = true;
            TraveledDistance = 0f;

            Vector3 direction = targetPosition - startPosition;
            if (direction != Vector3.Zero)
                direction.Normalize();
            Velocity = direction * speed;

            MaxDistance = Vector3.Distance(startPosition, targetPosition) + 30f;
        }

        public void Update(GameTime gameTime)
        {
            if (!IsActive) return;

            Vector3 movement = Velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;
            Position += movement;
            TraveledDistance += movement.Length();

            if (TraveledDistance >= MaxDistance)
            {
                IsActive = false;
            }
        }

        public bool CheckCollision(Enemy enemy)
        {
            if (!IsActive || !enemy.IsAlive) return false;
            
            // Enemies exist on the X-Z plane, height is mapped to Y
            // So we compare 3D position of projectile with 3D position of enemy
            float enemyHeight = enemy.Type switch
            {
                EnemyType.Runner => 5f,
                EnemyType.Warrior => 8f,
                EnemyType.Golem => 12f,
                EnemyType.Boss => 18f,
                _ => 8f
            };
            Vector3 enemy3DPos = new Vector3(enemy.Position.X, enemyHeight, enemy.Position.Y);
            
            float distance = Vector3.Distance(Position, enemy3DPos);
            float collisionRadius = enemy.Type switch
            {
                EnemyType.Runner => 8f,
                EnemyType.Warrior => 10f,
                EnemyType.Golem => 16f,
                EnemyType.Boss => 22f,
                _ => 10f
            };

            return distance < collisionRadius;
        }

        public void Draw3D(GraphicsDevice graphicsDevice, BasicEffect effect)
        {
            if (!IsActive) return;

            Color color = Type switch
            {
                ProjectileType.Fireball => Color.OrangeRed,
                ProjectileType.IceShard => Color.Cyan,
                _ => Color.White
            };

            float size = Type switch
            {
                ProjectileType.Fireball => 1.8f + Level * 0.4f,
                ProjectileType.IceShard => 1.2f + Level * 0.3f,
                _ => 1.5f
            };

            Geometry3D.DrawSphere(graphicsDevice, effect, Position, size, color);
        }
    }

    public enum ProjectileType
    {
        Fireball,
        IceShard
    }
}
