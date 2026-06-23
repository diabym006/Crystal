using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CrystalSiege.Utils;
using System;
using System.Collections.Generic;

namespace CrystalSiege.Entities
{
    /// <summary>
    /// Represents an enemy unit in 3D that moves along a defined path and takes elemental damage.
    /// </summary>
    public class Enemy
    {
        public int Id { get; set; }
        public Vector2 Position { get; set; }
        public float Health { get; set; }
        public float MaxHealth { get; set; }
        public float Speed { get; set; }
        public int GoldReward { get; set; }
        public bool IsAlive { get; set; }
        
        // Enemy class
        public EnemyType Type { get; set; }

        // Elemental states
        public float SlowDuration { get; set; }
        public float SlowAmount { get; set; }

        public float BurnDuration { get; set; }
        public float BurnDamagePerSec { get; set; }

        public float StunDuration { get; set; }

        private int pathIndex = 0;
        private List<Vector2> path;
        private float distanceAlongSegment = 0f;

        public Enemy(int id, List<Vector2> path, EnemyType type, int wave = 1)
        {
            Id = id;
            this.path = path;
            Type = type;
            Position = path[0];
            IsAlive = true;

            // Base stats per type
            float baseHP = 15f;
            float baseSpeed = 100f;
            int baseGold = 30;

            switch (type)
            {
                case EnemyType.Runner:
                    baseHP = 16f;
                    baseSpeed = 140f;
                    baseGold = 25;
                    break;
                case EnemyType.Warrior:
                    baseHP = 35f;
                    baseSpeed = 90f;
                    baseGold = 40;
                    break;
                case EnemyType.Golem:
                    baseHP = 90f;
                    baseSpeed = 50f;
                    baseGold = 80;
                    break;
                case EnemyType.Boss:
                    baseHP = 350f;
                    baseSpeed = 40f;
                    baseGold = 300;
                    break;
            }

            // Exponential scaling of health and speed based on wave difficulty
            float hpMult = (float)Math.Pow(1.15, wave - 1);
            float speedMult = Math.Min(1.6f, (float)Math.Pow(1.04, wave - 1));

            MaxHealth = (float)Math.Round(baseHP * hpMult);
            Health = MaxHealth;
            Speed = baseSpeed * speedMult;
            GoldReward = baseGold + (wave - 1) * 5;

            // Reset effects
            SlowDuration = 0f;
            SlowAmount = 0f;
            BurnDuration = 0f;
            BurnDamagePerSec = 0f;
            StunDuration = 0f;
        }

        public void Update(GameTime gameTime)
        {
            if (!IsAlive) return;

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Handle Stun
            if (StunDuration > 0)
            {
                StunDuration -= deltaTime;
            }

            // Handle Slow
            if (SlowDuration > 0)
            {
                SlowDuration -= deltaTime;
            }
            else
            {
                SlowAmount = 0f;
            }

            // Handle Burn (Fire DOT)
            if (BurnDuration > 0)
            {
                BurnDuration -= deltaTime;
                float burnTick = BurnDamagePerSec * deltaTime;
                TakeDamage(burnTick);
                if (!IsAlive) return;
            }

            // Calculate active speed
            float activeSpeed = Speed;
            if (StunDuration > 0)
            {
                activeSpeed = 0f; // Stunned!
            }
            else if (SlowDuration > 0)
            {
                activeSpeed = Speed * (1f - SlowAmount);
            }

            // Move along path segments
            if (activeSpeed > 0f && pathIndex < path.Count - 1)
            {
                Vector2 targetPosition = path[pathIndex + 1];
                Vector2 direction = targetPosition - Position;
                float segmentLength = direction.Length();
                
                if (segmentLength > 0.001f)
                    direction.Normalize();

                distanceAlongSegment += activeSpeed * deltaTime;

                if (distanceAlongSegment >= segmentLength)
                {
                    pathIndex++;
                    distanceAlongSegment -= segmentLength;

                    if (pathIndex >= path.Count - 1)
                    {
                        IsAlive = false; // Reached end of path (crystal)
                    }
                    else
                    {
                        Position = path[pathIndex];
                    }
                }
                else
                {
                    Vector2 segmentStart = path[pathIndex];
                    Position = segmentStart + direction * distanceAlongSegment;
                }
            }
        }

        public void TakeDamage(float damage)
        {
            if (!IsAlive) return;

            Health -= damage;
            if (Health <= 0)
            {
                Health = 0;
                IsAlive = false;
            }
        }

        public void ApplySlow(float duration, float slowPercentage)
        {
            // Keep the strongest slow effect
            if (slowPercentage >= SlowAmount || SlowDuration <= 0)
            {
                SlowAmount = MathHelper.Clamp(slowPercentage, 0f, 0.95f);
                SlowDuration = duration;
            }
        }

        public void ApplyBurn(float duration, float damagePerSec)
        {
            // Cumulative or overwrite
            BurnDuration = Math.Max(BurnDuration, duration);
            BurnDamagePerSec = Math.Max(BurnDamagePerSec, damagePerSec);
        }

        public void ApplyStun(float duration)
        {
            StunDuration = Math.Max(StunDuration, duration);
        }

        public bool HasReachedEnd()
        {
            return pathIndex >= path.Count - 1 && !IsAlive;
        }

        public void Draw3D(GraphicsDevice graphicsDevice, BasicEffect effect, float totalSeconds)
        {
            float height = Type switch
            {
                EnemyType.Runner => 0f,
                EnemyType.Warrior => 0f,
                EnemyType.Golem => 0f,
                EnemyType.Boss => 0f,
                _ => 0f
            };

            Vector3 pos3D = new Vector3(Position.X, height, Position.Y);
            GraphicsRenderer.DrawMonster3D(
                graphicsDevice, 
                effect, 
                pos3D, 
                (int)Type, 
                totalSeconds, 
                SlowDuration > 0, 
                BurnDuration > 0,
                StunDuration > 0
            );
        }
    }

    public enum EnemyType
    {
        Runner,
        Warrior,
        Golem,
        Boss
    }
}
