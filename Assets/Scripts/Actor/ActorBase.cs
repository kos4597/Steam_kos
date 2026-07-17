using System;
using System.Collections.Generic;
using Core.Animation;
using Management;
using UnityEngine;

namespace Actor
{
    public abstract class ActorBase : MonoBehaviour
    {
        [SerializeField] private Animator m_animator;
        [SerializeField] private SpriteRenderer m_spriteRenderer;
        [SerializeField] private bool m_spriteFacesLeftByDefault;
        [SerializeField] private int m_maxHealth = 5;

        public Vector2 Direction => m_Direction;
        protected Vector2 m_Direction;

        private readonly Dictionary<Type, FeatureBase> m_features = new();
        private readonly List<FeatureBase> m_featureOrder = new();

        public int MaxHealth => GetFeature<HitFeature>()?.MaxHealth ?? m_maxHealth;
        public int CurrentHealth => GetFeature<HitFeature>()?.CurrentHealth ?? 0;
        public bool IsDead => GetFeature<HitFeature>()?.IsDead ?? true;
        public IAnimationDriver AnimationDriver => GetFeature<AnimFeature>()?.AnimationDriver;

        protected virtual void Awake()
        {
            m_Direction = Vector2.right;
            SetupFeatures();
        }

        protected virtual void Start()
        {
            BattleManager.Instance.GetManagement<ActorManagement>()?.RegisterActor(GetActorKey(), this);
        }

        protected virtual void OnDestroy()
        {
            BattleManager.Instance.GetManagement<ActorManagement>()?.UnregisterActor(GetActorKey());
        }

        protected virtual string GetActorKey() => $"Actor_{GetInstanceID()}";

        protected virtual void Update()
        {
            foreach (var feature in m_featureOrder)
            {
                feature.UpdateFeature(Time.deltaTime);
            }
        }

        protected virtual void FixedUpdate()
        {
            foreach (var feature in m_featureOrder)
            {
                feature.FixedUpdateFeature(Time.fixedDeltaTime);
            }
        }

        protected virtual void SetupFeatures()
        {
            AddFeature(new HitFeature(this, m_maxHealth));
            AddFeature(new AnimFeature(this, m_animator));
        }

        protected TFeature AddFeature<TFeature>(TFeature feature) where TFeature : FeatureBase
        {
            m_features[typeof(TFeature)] = feature;
            m_featureOrder.Add(feature);
            feature.Init();
            return feature;
        }

        public TFeature GetFeature<TFeature>() where TFeature : FeatureBase
        {
            return m_features.TryGetValue(typeof(TFeature), out var feature) ? (TFeature)feature : null;
        }

        public void TakeDamage(int amount)
        {
            GetFeature<HitFeature>()?.TakeDamage(amount);
        }

        public virtual void OnHit()
        {
            BattleManager.Instance.GetManagement<ActorManagement>()?.NotifyActorHit(this);
        }

        public virtual void OnDeath()
        {
            BattleManager.Instance.GetManagement<ActorManagement>()?.NotifyActorDead(this);
        }

        public void SetSprite(Sprite sprite)
        {
            if (m_spriteRenderer != null)
            {
                m_spriteRenderer.sprite = sprite;
            }
        }

        public void SetAlpha(float alpha)
        {
            if (m_spriteRenderer != null)
            {
                Color color = m_spriteRenderer.color;
                color.a = alpha;
                m_spriteRenderer.color = color;
            }
        }

        public virtual void SetActorDirection(Vector3 direction)
        {
            if (direction.x > 0f)
            {
                m_Direction = Vector3.right;
            }
            else if (direction.x < 0f)
            {
                m_Direction = Vector3.left;
            }
        }

        protected virtual void LateUpdate()
        {
            if (m_spriteRenderer != null)
            {
                bool facingLeft = m_Direction.x < 0f;
                m_spriteRenderer.flipX = m_spriteFacesLeftByDefault ? !facingLeft : facingLeft;
            }
        }
    }
}
