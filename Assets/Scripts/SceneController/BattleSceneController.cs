using Actor;
using Management;
using Player;
using TMPro;
using UnityEngine;

public class BattleSceneController : SceneController
{
    [SerializeField]
    private TMP_Text m_waveCountText = null;
    [SerializeField]
    private GameObject m_ClearObj = null;
    [SerializeField]
    private GameObject m_DeadObj = null;
    [SerializeField]
    private Transform m_PlayerSpawnPos = null;

    private SpawnManagement m_spawnManagement;
    private ActorManagement m_actorManagement;

    protected override void Awake()
    {
        base.Awake();
        BattleManager.Instance.Init();
    }

    protected override void Start()
    {
        base.Start();

        if (m_ClearObj != null)
        {
            m_ClearObj.SetActive(false);
        }

        if(m_DeadObj != null)
        {
            m_DeadObj.SetActive(false);
        }

        if (m_PlayerSpawnPos != null)
        {
            ActorPlayer player = FindFirstObjectByType<ActorPlayer>();
            if (player != null)
            {
                player.SetRespawnPoint(m_PlayerSpawnPos);
                player.transform.position = m_PlayerSpawnPos.position;
            }
        }

        m_actorManagement = BattleManager.Instance.GetManagement<ActorManagement>();
        if (m_actorManagement != null)
        {
            m_actorManagement.OnActorDead += HandleActorDead;
        }

        m_spawnManagement = BattleManager.Instance.GetManagement<SpawnManagement>();
        if (m_spawnManagement == null)
            return;

        m_spawnManagement.OnWaveStarted += HandleWaveStarted;
        m_spawnManagement.OnGameClear += HandleGameClear;

        // Init()이 Awake() 시점에 이미 첫 웨이브를 스폰해서 이벤트를 놓쳤을 수 있으니 구독 직후 동기화
        if (m_spawnManagement.CurrentWave >= 0)
        {
            HandleWaveStarted(m_spawnManagement.CurrentWave);
        }
    }

    private void OnDestroy()
    {
        if (m_actorManagement != null)
        {
            m_actorManagement.OnActorDead -= HandleActorDead;
        }

        if (m_spawnManagement == null)
            return;

        m_spawnManagement.OnWaveStarted -= HandleWaveStarted;
        m_spawnManagement.OnGameClear -= HandleGameClear;
    }

    private void HandleActorDead(ActorBase actor)
    {
        if (actor is ActorPlayer)
        {
            HandleDeadObj();
        }
    }

    private void HandleWaveStarted(int waveIndex)
    {
        if (m_waveCountText != null)
        {
            m_waveCountText.text = $"Wave {waveIndex + 1}/{m_spawnManagement.TotalWaveCount}";
        }
    }

    private void HandleGameClear()
    {
        if (m_ClearObj != null)
        {
            m_ClearObj.SetActive(true);
        }
    }

    private void HandleDeadObj()
    {
        if (m_DeadObj != null)
        {
            m_DeadObj.SetActive(true);
        }
    }
}
