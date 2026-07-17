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
    [SerializeField] 
    private GameObject[] m_HpObj = null;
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
            m_actorManagement.OnActorHit += HandleActorHit;
            m_actorManagement.OnActorRevive += HandleActorRevive;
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
            m_actorManagement.OnActorHit -= HandleActorHit;
            m_actorManagement.OnActorRevive -= HandleActorRevive;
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
            ClearHpObj();
        }
    }

    private void HandleActorHit(ActorBase actor)
    {
        if (actor is ActorPlayer)
        {
            HandleHpObj();
        }
    }

    private void HandleActorRevive(ActorBase actor)
    {
        if (actor is ActorPlayer)
        {
            ResetHpObj();

            if (m_DeadObj != null)
            {
                m_DeadObj.SetActive(false);
            }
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

    private void HandleHpObj()
    {
        if (m_HpObj == null)
            return;

        for (int i = m_HpObj.Length - 1; i >= 0; i--)
        {
            if (m_HpObj[i] != null && m_HpObj[i].activeSelf)
            {
                m_HpObj[i].SetActive(false);
                break;
            }
        }
    }

    private void ResetHpObj()
    {
        if (m_HpObj == null)
            return;

        foreach (var hpObj in m_HpObj)
        {
            if (hpObj != null)
            {
                hpObj.SetActive(true);
            }
        }
    }

    private void ClearHpObj()
    {
        if (m_HpObj == null)
            return;

        foreach (var hpObj in m_HpObj)
        {
            if (hpObj != null)
            {
                hpObj.SetActive(false);
            }
        }
    }
}
