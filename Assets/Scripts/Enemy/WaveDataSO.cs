using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    [System.Serializable]
    public class WaveSpawnEntry
    {
        [SerializeField] private MonsterData m_data;
        [SerializeField] private Sprite m_sprite;

        public MonsterData Data => m_data;
        public Sprite Sprite => m_sprite;
    }

    [System.Serializable]
    public class WaveEntry
    {
        [SerializeField] private List<WaveSpawnEntry> m_spawns;

        public List<WaveSpawnEntry> Spawns => m_spawns;
    }

    [CreateAssetMenu(fileName = "WaveData", menuName = "Steam_kos/Enemy/Wave Data")]
    public class WaveDataSO : ScriptableObject
    {
        [SerializeField] private float m_timeBetweenWaves = 3f;
        [SerializeField] private List<WaveEntry> m_waves;

        public float TimeBetweenWaves => m_timeBetweenWaves;
        public int WaveCount => m_waves?.Count ?? 0;

        public List<WaveSpawnEntry> GetWaveSpawns(int waveIndex)
        {
            return waveIndex >= 0 && waveIndex < WaveCount ? m_waves[waveIndex].Spawns : null;
        }
    }
}
