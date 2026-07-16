using Player;
using UnityEngine;

namespace Actor
{
    public class HitFeature : FeatureBase
    {
        public int MaxHealth { get; }
        public int CurrentHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0;
        public bool IsInvincible => m_invincibleTimer > 0f;

        private float m_invincibleTimer;

        public HitFeature(ActorBase owner, int maxHealth) : base(owner)
        {
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
        }

        public override void UpdateFeature(float deltaTime)
        {
            if (m_invincibleTimer > 0f)
            {
                m_invincibleTimer -= deltaTime;
            }
        }

        public void ResetHealth()
        {
            CurrentHealth = MaxHealth;
        }

        public void SetInvincible(float duration)
        {
            m_invincibleTimer = duration;
        }

        public void TakeDamage(int amount)
        {
            if (IsDead)
                return;

            if (IsInvincible)
                return;

            var blockFeature = Owner.GetFeature<BlockFeature>();
            if (blockFeature != null && blockFeature.IsParryWindowOpen)
            {
                blockFeature.OnParried();
                return;
            }

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);

            if (IsDead)
            {
                Owner.OnDeath();
            }
            else
            {
                Owner.OnHit();
            }
        }
    }
}
