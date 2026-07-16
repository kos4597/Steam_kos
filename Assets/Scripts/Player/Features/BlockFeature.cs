using Actor;
using Management;
using Player.States;
using UnityEngine;

namespace Player
{
    public class BlockFeature : FeatureBase
    {
        private readonly GameObject m_blockFlashPrefab;
        private readonly Transform m_blockFlashSpawnPoint;
        private readonly PlayerStatSO m_stat;

        private float m_blockElapsed;

        public bool IsBlocking { get; private set; }
        public bool IsParryWindowOpen => IsBlocking && m_blockElapsed <= m_stat.ParryWindow;

        public BlockFeature(ActorPlayer owner, GameObject blockFlashPrefab, Transform blockFlashSpawnPoint, PlayerStatSO stat) : base(owner)
        {
            m_blockFlashPrefab = blockFlashPrefab;
            m_blockFlashSpawnPoint = blockFlashSpawnPoint;
            m_stat = stat;
        }

        public override void UpdateFeature(float deltaTime)
        {
            if (!IsBlocking)
                return;

            m_blockElapsed += deltaTime;

            if (m_blockElapsed > m_stat.ParryWindow)
            {
                IsBlocking = false;

                var ai = Owner.GetFeature<AIFeature>();
                if (ai.CurrentState.GetState() == EActorState.Block)
                {
                    ai.ChangeToMoveOrIdle(Owner.GetFeature<MoveFeature>().MoveInput);
                }
            }
        }

        public void Block()
        {
            var ai = Owner.GetFeature<AIFeature>();
            if (!ai.CanBlock)
                return;

            IsBlocking = true;
            m_blockElapsed = 0f;
            Owner.GetFeature<MoveFeature>().StopMove();
            ai.ChangeStateIfNeeded(EActorState.Block, m => new BlockState(m));
        }

        public void BlockCanceled()
        {
            IsBlocking = false;

            var ai = Owner.GetFeature<AIFeature>();
            if (ai.CurrentState.GetState() == EActorState.Block)
            {
                ai.ChangeToMoveOrIdle(Owner.GetFeature<MoveFeature>().MoveInput);
            }
        }

        public void OnParried()
        {
            if (m_blockFlashPrefab != null)
            {
                Vector3 spawnPosition = m_blockFlashSpawnPoint != null ? m_blockFlashSpawnPoint.position : Owner.transform.position;
                Object.Instantiate(m_blockFlashPrefab, spawnPosition, Quaternion.identity);
            }

            BattleManager.Instance.GetManagement<CameraManagement>()?.Shake(m_stat.ParryShakeDuration, m_stat.ParryShakeMagnitude);
        }
    }
}
