using System;
using System.Collections.Generic;
using Actor;
using Enemy;
using Player;
using UnityEngine;

namespace Management
{
    public class SpawnManagement : BaseManagement
    {
        public event Action<int> OnWaveStarted;
        public event Action OnGameClear;

        private WaveSpawner m_spawner;
        private Transform m_playerTransform;
        private readonly List<ActorBase> m_aliveMonsters = new();

        private int m_currentWave = -1;
        private float m_nextWaveTimer;
        private bool m_allWavesSpawned;

        public int CurrentWave => m_currentWave;
        public int TotalWaveCount => m_spawner != null && m_spawner.WaveData != null ? m_spawner.WaveData.WaveCount : 0;
        public bool IsGameClear { get; private set; }

        public override void Init()
        {
            m_spawner = UnityEngine.Object.FindFirstObjectByType<WaveSpawner>();
            m_playerTransform = UnityEngine.Object.FindFirstObjectByType<ActorPlayer>()?.transform;

            if (m_spawner == null)
            {
                Debug.LogWarning("[SpawnManagement] 씬에 WaveSpawner가 없습니다. 스폰이 동작하지 않습니다.");
                return;
            }

            if (m_spawner.WaveData == null)
            {
                Debug.LogWarning("[SpawnManagement] WaveSpawner의 Wave Data가 비어있습니다.");
                return;
            }

            StartWave(0);
        }

        public override void Update(float deltaTime)
        {
            if (m_spawner == null || IsGameClear)
                return;

            m_aliveMonsters.RemoveAll(monster =>
            {
                if (monster == null)
                    return true;

                if (!monster.IsDead)
                    return false;

                UnityEngine.Object.Destroy(monster.gameObject);
                return true;
            });

            if (m_allWavesSpawned)
            {
                if (m_aliveMonsters.Count == 0)
                {
                    IsGameClear = true;
                    Debug.Log("[SpawnManagement] Game Clear!");
                    OnGameClear?.Invoke();
                }
                return;
            }

            m_nextWaveTimer -= deltaTime;
            if (m_nextWaveTimer <= 0f)
            {
                AdvanceWave();
            }
        }

        public override void Clear()
        {
            m_aliveMonsters.Clear();
        }

        public override void Reset()
        {
            Clear();
            m_currentWave = -1;
            m_nextWaveTimer = 0f;
            m_allWavesSpawned = false;
            IsGameClear = false;
        }

        private void AdvanceWave()
        {
            int nextWave = m_currentWave + 1;
            if (nextWave >= m_spawner.WaveData.WaveCount)
            {
                m_allWavesSpawned = true;
                return;
            }

            StartWave(nextWave);
        }

        private void StartWave(int waveIndex)
        {
            m_currentWave = waveIndex;

            List<WaveSpawnEntry> spawns = m_spawner.WaveData.GetWaveSpawns(waveIndex);
            if (spawns == null)
            {
                Debug.LogWarning($"[SpawnManagement] Wave {waveIndex + 1}에 등록된 스폰 정보가 없습니다.");
                return;
            }

            if (m_spawner.MonsterPrefab == null)
            {
                Debug.LogWarning("[SpawnManagement] WaveSpawner의 Monster Prefab이 비어있습니다.");
                return;
            }

            for (int i = 0; i < spawns.Count; i++)
            {
                WaveSpawnEntry spawn = spawns[i];
                if (spawn?.Data == null)
                {
                    Debug.LogWarning($"[SpawnManagement] Wave {waveIndex + 1}의 {i}번 항목에 MonsterData가 비어있어 건너뜁니다.");
                    continue;
                }

                Transform spawnPoint = m_spawner.SpawnPoints != null && m_spawner.SpawnPoints.Length > 0
                    ? m_spawner.SpawnPoints[i % m_spawner.SpawnPoints.Length]
                    : null;

                Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : Vector3.zero;
                GameObject instance = UnityEngine.Object.Instantiate(m_spawner.MonsterPrefab, spawnPos, Quaternion.identity);

                if (instance.TryGetComponent<ActorMonster>(out var monster))
                {
                    monster.SetData(spawn.Data, spawn.Sprite);
                    monster.SetTarget(m_playerTransform);
                }
                else
                {
                    Debug.LogWarning("[SpawnManagement] Monster Prefab에 ActorMonster 컴포넌트가 없습니다.");
                }

                if (instance.TryGetComponent<ActorBase>(out var actor))
                {
                    m_aliveMonsters.Add(actor);
                }
            }

            m_nextWaveTimer = m_spawner.WaveData.TimeBetweenWaves;

            OnWaveStarted?.Invoke(waveIndex);
            Debug.Log($"[SpawnManagement] Wave {waveIndex + 1}/{m_spawner.WaveData.WaveCount} started ({spawns.Count} monsters)");
        }
    }
}
