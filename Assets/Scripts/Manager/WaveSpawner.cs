using Enemy;
using UnityEngine;

namespace Management
{
    /// <summary>
    /// 씬에 배치하는 웨이브 스폰 설정 컴포넌트.
    /// SpawnManagement가 이 컴포넌트를 찾아서 웨이브 데이터/스폰 위치를 읽는다.
    /// </summary>
    public class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private WaveDataSO m_waveData;
        [SerializeField] private GameObject m_monsterPrefab;
        [SerializeField] private Transform[] m_spawnPoints;

        public WaveDataSO WaveData => m_waveData;
        public GameObject MonsterPrefab => m_monsterPrefab;
        public Transform[] SpawnPoints => m_spawnPoints;
    }
}
