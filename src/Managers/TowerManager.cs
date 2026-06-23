using CrystalSiege.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace CrystalSiege.Managers
{
    /// <summary>
    /// Coordinates elemental attacks (Fire explosions, Ice slows, Chain lightning beams)
    /// and manages active towers and projectiles.
    /// </summary>
    public class TowerManager
    {
        private List<Tower> towers;
        private List<Projectile> projectiles;
        private List<LightningBeam> activeBeams;
        private int nextTowerId = 0;
        private int nextProjectileId = 0;

        public event Action<Tower>? OnTowerPlaced;
        public event Action<Tower>? OnTowerUpgraded;
        public event Action<Tower>? OnTowerSold;

        public TowerManager()
        {
            towers = new List<Tower>();
            projectiles = new List<Projectile>();
            activeBeams = new List<LightningBeam>();
        }

        public bool PlaceTower(Vector2 position, TowerType type, ResourceManager resources)
        {
            Tower newTower = new Tower(nextTowerId++, position, type);
            
            if (!resources.CanAfford(newTower.Cost))
                return false;

            resources.RemoveGold(newTower.Cost);
            towers.Add(newTower);
            OnTowerPlaced?.Invoke(newTower);
            return true;
        }

        public bool UpgradeTower(Tower tower, ResourceManager resources)
        {
            int upgradeCost = tower.GetUpgradeCost();
            
            if (!resources.CanAfford(upgradeCost))
                return false;

            resources.RemoveGold(upgradeCost);
            tower.Upgrade();
            OnTowerUpgraded?.Invoke(tower);
            return true;
        }

        public void SellTower(Tower tower, ResourceManager resources)
        {
            int refund = tower.GetSellValue();
            resources.AddGold(refund);
            towers.Remove(tower);
            OnTowerSold?.Invoke(tower);
        }

        public void Update(GameTime gameTime, List<Enemy> enemies)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // 1. Update active lightning beams lifetime
            for (int i = activeBeams.Count - 1; i >= 0; i--)
            {
                activeBeams[i].Duration -= deltaTime;
                if (activeBeams[i].Duration <= 0)
                {
                    activeBeams.RemoveAt(i);
                }
            }

            // 2. Update towers and handle firing
            foreach (Tower tower in towers)
            {
                tower.Update(gameTime);

                Enemy? target = FindTarget(tower, enemies);
                if (target != null && tower.CanShoot())
                {
                    FireTowerWeapon(tower, target, enemies);
                    tower.ResetFireTimer();
                }
            }

            // 3. Update projectiles (fireballs and ice shards)
            for (int i = projectiles.Count - 1; i >= 0; i--)
            {
                Projectile proj = projectiles[i];
                proj.Update(gameTime);

                if (!proj.IsActive)
                {
                    projectiles.RemoveAt(i);
                    continue;
                }

                // Check collisions with active enemies
                foreach (Enemy enemy in enemies)
                {
                    if (proj.CheckCollision(enemy))
                    {
                        ExplodeProjectile(proj, enemy, enemies);
                        projectiles.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        private void FireTowerWeapon(Tower tower, Enemy mainTarget, List<Enemy> allEnemies)
        {
            // Tower height offsets for 3D visual firing point
            float towerHeight = tower.Type switch
            {
                TowerType.Brasier => 20f + tower.Level * 2 + 8f,
                TowerType.Givre => 22f + tower.Level * 2 + 5f,
                TowerType.Eclair => 25f + tower.Level * 2 + 4f,
                _ => 20f
            };

            Vector3 startPos = new Vector3(tower.Position.X, towerHeight, tower.Position.Y);
            
            float enemyHeight = mainTarget.Type switch
            {
                EnemyType.Runner => 5f,
                EnemyType.Warrior => 8f,
                EnemyType.Golem => 12f,
                EnemyType.Boss => 18f,
                _ => 8f
            };
            Vector3 targetPos = new Vector3(mainTarget.Position.X, enemyHeight, mainTarget.Position.Y);

            switch (tower.Type)
            {
                case TowerType.Brasier:
                    // Fire a Fireball projectile
                    Projectile fireball = new Projectile(
                        nextProjectileId++,
                        startPos,
                        targetPos,
                        280f, // speed
                        tower.Damage,
                        ProjectileType.Fireball,
                        tower.Level
                    );
                    projectiles.Add(fireball);
                    break;

                case TowerType.Givre:
                    // Fire an IceShard projectile
                    Projectile iceShard = new Projectile(
                        nextProjectileId++,
                        startPos,
                        targetPos,
                        380f, // fast speed
                        tower.Damage,
                        ProjectileType.IceShard,
                        tower.Level
                    );
                    projectiles.Add(iceShard);
                    break;

                case TowerType.Eclair:
                    // Instant Chain Lightning!
                    TriggerChainLightning(tower, startPos, mainTarget, allEnemies);
                    break;
            }
        }

        private void TriggerChainLightning(Tower tower, Vector3 startPos, Enemy firstTarget, List<Enemy> allEnemies)
        {
            // Set first beam
            float enemyHeight = firstTarget.Type switch
            {
                EnemyType.Runner => 5f,
                EnemyType.Warrior => 8f,
                EnemyType.Golem => 12f,
                EnemyType.Boss => 18f,
                _ => 8f
            };
            Vector3 targetPos = new Vector3(firstTarget.Position.X, enemyHeight, firstTarget.Position.Y);

            activeBeams.Add(new LightningBeam(startPos, targetPos, 0.15f, Color.Yellow));
            firstTarget.TakeDamage(tower.Damage);
            if (tower.Level >= 3)
            {
                firstTarget.ApplyStun(0.2f); // brief micro-stun
            }

            int chainLimit = tower.Level switch
            {
                1 => 0, // no chains at lvl 1
                2 => 2, // chains up to 2 extra
                3 => 4, // chains up to 4 extra
                _ => 0
            };

            if (chainLimit > 0)
            {
                Enemy currentChainSource = firstTarget;
                Vector3 currentSourcePos = targetPos;
                
                List<Enemy> hitList = new List<Enemy> { firstTarget };

                for (int i = 0; i < chainLimit; i++)
                {
                    // Find closest unhit enemy within bounce range (100 units)
                    Enemy? nextTarget = null;
                    float closestDist = 100f;

                    foreach (Enemy potentialTarget in allEnemies)
                    {
                        if (!potentialTarget.IsAlive || hitList.Contains(potentialTarget))
                            continue;

                        float dist = Vector2.Distance(currentChainSource.Position, potentialTarget.Position);
                        if (dist < closestDist)
                        {
                            closestDist = dist;
                            nextTarget = potentialTarget;
                        }
                    }

                    if (nextTarget == null) break;

                    // Chain hit
                    float nextHeight = nextTarget.Type switch
                    {
                        EnemyType.Runner => 5f,
                        EnemyType.Warrior => 8f,
                        EnemyType.Golem => 12f,
                        EnemyType.Boss => 18f,
                        _ => 8f
                    };
                    Vector3 nextPos = new Vector3(nextTarget.Position.X, nextHeight, nextTarget.Position.Y);

                    activeBeams.Add(new LightningBeam(currentSourcePos, nextPos, 0.15f, Color.Gold));
                    
                    // Reduced damage for subsequent chains
                    float chainDamage = tower.Damage * (1.0f - (i + 1) * 0.15f);
                    nextTarget.TakeDamage(Math.Max(1f, chainDamage));
                    
                    if (tower.Level >= 3)
                    {
                        nextTarget.ApplyStun(0.2f);
                    }

                    hitList.Add(nextTarget);
                    currentChainSource = nextTarget;
                    currentSourcePos = nextPos;
                }
            }
        }

        private void ExplodeProjectile(Projectile proj, Enemy hitEnemy, List<Enemy> allEnemies)
        {
            if (proj.Type == ProjectileType.Fireball)
            {
                // Fireball explosion!
                float splashRadius = proj.Level switch
                {
                    1 => 0f,
                    2 => 40f,
                    3 => 70f,
                    _ => 0f
                };

                hitEnemy.TakeDamage(proj.Damage);

                if (proj.Level >= 3)
                {
                    // Level 3 Fire burns the direct target
                    hitEnemy.ApplyBurn(4f, proj.Damage * 0.35f); // 4 seconds of burn DOT
                }

                if (splashRadius > 0f)
                {
                    foreach (Enemy potentialTarget in allEnemies)
                    {
                        if (!potentialTarget.IsAlive || potentialTarget == hitEnemy)
                            continue;

                        float dist = Vector2.Distance(hitEnemy.Position, potentialTarget.Position);
                        if (dist <= splashRadius)
                        {
                            // Splash damage falls off by distance
                            float factor = 1.0f - (dist / splashRadius) * 0.3f;
                            float dmg = proj.Damage * factor;
                            potentialTarget.TakeDamage(dmg);

                            if (proj.Level >= 3)
                            {
                                potentialTarget.ApplyBurn(3.0f, proj.Damage * 0.2f);
                            }
                        }
                    }
                }
            }
            else if (proj.Type == ProjectileType.IceShard)
            {
                // IceShard freeze/slow effect
                float slowAmt = proj.Level switch
                {
                    1 => 0.30f,
                    2 => 0.50f,
                    3 => 0.70f,
                    _ => 0.30f
                };
                float duration = proj.Level switch
                {
                    1 => 2.0f,
                    2 => 3.0f,
                    3 => 3.5f,
                    _ => 2.0f
                };

                hitEnemy.TakeDamage(proj.Damage);
                
                if (proj.Level >= 3)
                {
                    // Lvl 3 Ice: Slow area splash
                    float areaRadius = 55f;
                    hitEnemy.ApplySlow(duration, slowAmt);
                    
                    foreach (Enemy potentialTarget in allEnemies)
                    {
                        if (!potentialTarget.IsAlive || potentialTarget == hitEnemy)
                            continue;

                        float dist = Vector2.Distance(hitEnemy.Position, potentialTarget.Position);
                        if (dist <= areaRadius)
                        {
                            // Area slow (slightly weaker slow for splashed enemies)
                            potentialTarget.ApplySlow(duration * 0.8f, slowAmt * 0.7f);
                        }
                    }
                }
                else
                {
                    hitEnemy.ApplySlow(duration, slowAmt);
                }
            }
        }

        private Enemy? FindTarget(Tower tower, List<Enemy> enemies)
        {
            Enemy? closest = null;
            float closestDistance = tower.Range;

            foreach (Enemy enemy in enemies)
            {
                if (!enemy.IsAlive) continue;

                float distance = Vector2.Distance(tower.Position, enemy.Position);
                if (distance < closestDistance)
                {
                    closest = enemy;
                    closestDistance = distance;
                }
            }

            return closest;
        }

        public List<Tower> GetTowers() => new List<Tower>(towers);
        public List<Projectile> GetProjectiles() => new List<Projectile>(projectiles);
        public List<LightningBeam> GetActiveBeams() => new List<LightningBeam>(activeBeams);

        public Tower? GetTowerAtPosition(Vector2 position, float clickRadius = 22f)
        {
            foreach (Tower tower in towers)
            {
                if (Vector2.Distance(tower.Position, position) < clickRadius)
                    return tower;
            }
            return null;
        }

        public void Reset()
        {
            towers.Clear();
            projectiles.Clear();
            activeBeams.Clear();
            nextTowerId = 0;
            nextProjectileId = 0;
        }
    }

    /// <summary>
    /// A visual line representing a chain lightning hit in 3D space.
    /// </summary>
    public class LightningBeam
    {
        public Vector3 Start { get; set; }
        public Vector3 End { get; set; }
        public float Duration { get; set; }
        public Color Color { get; set; }

        public LightningBeam(Vector3 start, Vector3 end, float duration, Color color)
        {
            Start = start;
            End = end;
            Duration = duration;
            Color = color;
        }
    }
}
