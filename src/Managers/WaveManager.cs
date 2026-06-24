using Microsoft.Xna.Framework;
using CrystalSiege.Entities;
using System;
using System.Collections.Generic;

namespace CrystalSiege.Managers
{
    /// <summary>
    /// Manages spawning queues, progression, and difficulty scaling of enemy waves.
    /// </summary>
    public class WaveManager
    {
        public int CurrentWave { get; private set; }
        public int TotalEnemiesSpawned { get; private set; }
        public int EnemiesDefeated { get; private set; }
        public bool IsWaveActive { get; private set; }
        public float WaveProgress { get; private set; }

        private List<Enemy> activeEnemies;
        private List<Vector2> enemyPath;
        private List<EnemyType> spawnQueue;
        
        private float timeSinceLastSpawn = 0f;
        private float spawnInterval = 1.2f;
        private int enemiesToSpawnThisWave = 0;
        private int enemiesSpawnedThisWave = 0;
        private int nextEnemyId = 0;

        public event Action? OnWaveStarted;
        public event Action? OnWaveCompleted;
        public event Action<Enemy>? OnEnemySpawned;

        public WaveManager(List<Vector2> path)
        {
            enemyPath = path;
            activeEnemies = new List<Enemy>();
            spawnQueue = new List<EnemyType>();
            CurrentWave = 0;
        }

        public void StartWave()
        {
            CurrentWave++;
            IsWaveActive = true;
            TotalEnemiesSpawned = 0;
            enemiesSpawnedThisWave = 0;
            timeSinceLastSpawn = 0f;
            
            // Build queue
            spawnQueue.Clear();
            BuildSpawnQueue(CurrentWave);
            enemiesToSpawnThisWave = spawnQueue.Count;

            // Spawn rate gets slightly faster as waves go up
            spawnInterval = Math.Max(0.5f, 1.6f - (CurrentWave * 0.08f));

            OnWaveStarted?.Invoke();
        }

        private void BuildSpawnQueue(int wave)
        {
            if (wave == 1)
            {
                // Simple entry wave
                AddEnemiesToQueue(EnemyType.Runner, 3);
                AddEnemiesToQueue(EnemyType.Warrior, 2);
            }
            else if (wave == 2)
            {
                AddEnemiesToQueue(EnemyType.Runner, 4);
                AddEnemiesToQueue(EnemyType.Warrior, 4);
            }
            else if (wave == 3)
            {
                // Introduce Golem
                AddEnemiesToQueue(EnemyType.Runner, 3);
                AddEnemiesToQueue(EnemyType.Warrior, 3);
                AddEnemiesToQueue(EnemyType.Golem, 1);
            }
            else if (wave == 4)
            {
                AddEnemiesToQueue(EnemyType.Runner, 5);
                AddEnemiesToQueue(EnemyType.Warrior, 4);
                AddEnemiesToQueue(EnemyType.Golem, 2);
            }
            else if (wave == 5)
            {
                // First Boss Wave!
                AddEnemiesToQueue(EnemyType.Runner, 4);
                AddEnemiesToQueue(EnemyType.Warrior, 3);
                AddEnemiesToQueue(EnemyType.Golem, 2);
                AddEnemiesToQueue(EnemyType.Boss, 1);
            }
            else if (wave < 10)
            {
                // Progressive increase
                AddEnemiesToQueue(EnemyType.Runner, wave + 2);
                AddEnemiesToQueue(EnemyType.Warrior, wave);
                AddEnemiesToQueue(EnemyType.Golem, wave / 2);
                if (wave % 2 == 0) AddEnemiesToQueue(EnemyType.Runner, 3); // some extra speed
            }
            else if (wave == 10)
            {
                // Double boss wave!
                AddEnemiesToQueue(EnemyType.Warrior, 6);
                AddEnemiesToQueue(EnemyType.Golem, 4);
                AddEnemiesToQueue(EnemyType.Boss, 2);
            }
            else
            {
                // Endless scaling
                AddEnemiesToQueue(EnemyType.Runner, wave);
                AddEnemiesToQueue(EnemyType.Warrior, wave - 2);
                AddEnemiesToQueue(EnemyType.Golem, wave / 2);
                AddEnemiesToQueue(EnemyType.Boss, wave / 5);
            }

            // Shuffle queue slightly so types interleave
            ShuffleSpawnQueue();
        }

        private void AddEnemiesToQueue(EnemyType type, int count)
        {
            for (int i = 0; i < count; i++)
            {
                spawnQueue.Add(type);
            }
        }

        private void ShuffleSpawnQueue()
        {
            // Simple shuffle to prevent all golems spawning together
            Random rng = new Random();
            int n = spawnQueue.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                EnemyType value = spawnQueue[k];
                spawnQueue[k] = spawnQueue[n];
                spawnQueue[n] = value;
            }
        }

        public void Update(GameTime gameTime)
        {
            if (!IsWaveActive) return;

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // 1. Remove dead/reached-end enemies from the PREVIOUS frame
            for (int i = activeEnemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = activeEnemies[i];
                if (!enemy.IsAlive)
                {
                    if (!enemy.HasReachedEnd())
                    {
                        EnemiesDefeated++;
                    }
                    activeEnemies.RemoveAt(i);
                }
            }

            // Spawn enemies
            timeSinceLastSpawn += deltaTime;
            while (timeSinceLastSpawn >= spawnInterval && enemiesSpawnedThisWave < enemiesToSpawnThisWave)
            {
                SpawnEnemyFromQueue();
                timeSinceLastSpawn -= spawnInterval;
            }

            // Update active enemies
            for (int i = activeEnemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = activeEnemies[i];
                enemy.Update(gameTime);
            }

            // Check wave completion
            if (enemiesSpawnedThisWave >= enemiesToSpawnThisWave && activeEnemies.Count == 0)
            {
                IsWaveActive = false;
                OnWaveCompleted?.Invoke();
            }

            // WaveProgress is based on how many have spawned + defeated
            if (enemiesToSpawnThisWave > 0)
            {
                WaveProgress = (float)enemiesSpawnedThisWave / enemiesToSpawnThisWave;
            }
        }

        private void SpawnEnemyFromQueue()
        {
            if (enemiesSpawnedThisWave >= spawnQueue.Count) return;

            EnemyType typeToSpawn = spawnQueue[enemiesSpawnedThisWave];
            Enemy enemy = new Enemy(nextEnemyId++, enemyPath, typeToSpawn, CurrentWave);
            
            activeEnemies.Add(enemy);
            enemiesSpawnedThisWave++;
            TotalEnemiesSpawned++;
            OnEnemySpawned?.Invoke(enemy);
        }

        public List<Enemy> GetActiveEnemies()
        {
            return new List<Enemy>(activeEnemies);
        }

        public void Reset()
        {
            CurrentWave = 0;
            TotalEnemiesSpawned = 0;
            EnemiesDefeated = 0;
            IsWaveActive = false;
            activeEnemies.Clear();
            spawnQueue.Clear();
        }
    }
}
