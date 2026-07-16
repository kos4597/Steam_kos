using Actor;
using Core.FSM;
using Management;
using Player.States;
using UnityEngine;

namespace Player
{
    public class MoveFeature : FeatureBase
    {
        private readonly Rigidbody2D m_rigidbody;
        private readonly LayerMask m_collisionLayer;
        private readonly Sensor m_groundSensor;
        private readonly PlayerStatSO m_stat;

        private ContactFilter2D m_moveFilter;
        private readonly RaycastHit2D[] m_castResults = new RaycastHit2D[4];

        private float m_horizontalVelocity;
        private float m_verticalVelocity;

        private bool m_wasGrounded = true;
        private float m_rollElapsed;
        private float m_rollCooldownTimer;
        private float m_coyoteTimer;

        public Vector2 MoveInput { get; private set; }

        private bool IsGrounded => m_groundSensor.IsDetected;

        public MoveFeature(ActorPlayer owner, Rigidbody2D rigidbody, LayerMask collisionLayer, Sensor groundSensor, PlayerStatSO stat)
            : base(owner)
        {
            m_rigidbody = rigidbody;
            m_collisionLayer = collisionLayer;
            m_groundSensor = groundSensor;
            m_stat = stat;
        }

        public override void Init()
        {
            m_moveFilter = new ContactFilter2D();
            m_moveFilter.SetLayerMask(m_collisionLayer);
            m_moveFilter.useTriggers = false;

            m_rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
            Physics2D.queriesStartInColliders = false;
        }

        public override void UpdateFeature(float deltaTime)
        {
            var ai = Owner.GetFeature<AIFeature>();

            if (m_rollCooldownTimer > 0f)
            {
                m_rollCooldownTimer -= deltaTime;
            }

            if (ai.CurrentState.GetState() == EActorState.Roll)
            {
                m_rollElapsed += deltaTime;
                if (m_rollElapsed >= m_stat.RollDuration)
                {
                    ai.ChangeToMoveOrIdle(MoveInput);
                }
            }

            if (ai.CurrentState.GetState() == EActorState.Jump && m_verticalVelocity <= 0f)
            {
                ai.ChangeStateIfNeeded(EActorState.Fall, m => new FallState(m));
            }

            bool grounded = IsGrounded;
            if (grounded && !m_wasGrounded)
            {
                if (Mathf.Abs(MoveInput.x) <= 0f)
                {
                    m_horizontalVelocity = 0f;
                }

                EActorState currentState = ai.CurrentState.GetState();
                if (currentState == EActorState.Jump || currentState == EActorState.Fall)
                {
                    ai.ChangeToMoveOrIdle(MoveInput);
                }
            }
            else if (!grounded && m_wasGrounded)
            {
                EActorState currentState = ai.CurrentState.GetState();
                if (currentState == EActorState.Idle || currentState == EActorState.Run)
                {
                    ai.ChangeStateIfNeeded(EActorState.Fall, m => new FallState(m));
                }
            }
            m_wasGrounded = grounded;

            if (grounded)
            {
                m_coyoteTimer = m_stat.CoyoteTime;
            }
            else if (m_coyoteTimer > 0f)
            {
                m_coyoteTimer -= deltaTime;
            }
        }

        public override void FixedUpdateFeature(float deltaTime)
        {
            var ai = Owner.GetFeature<AIFeature>();

            if (ai.CurrentState.GetState() != EActorState.Roll)
            {
                if (!IsGrounded)
                {
                    m_verticalVelocity = Mathf.Max(m_verticalVelocity - m_stat.Gravity * deltaTime, -m_stat.MaxFallSpeed);
                }
                else if (m_verticalVelocity < 0f)
                {
                    m_verticalVelocity = 0f;
                }
            }

            Vector2 delta = Vector2.zero;

            if (m_horizontalVelocity != 0f)
            {
                Vector2 direction = m_horizontalVelocity > 0f ? Vector2.right : Vector2.left;
                delta += ComputeAxisDelta(direction, Mathf.Abs(m_horizontalVelocity) * deltaTime);
            }

            if (m_verticalVelocity != 0f)
            {
                Vector2 direction = m_verticalVelocity > 0f ? Vector2.up : Vector2.down;
                delta += ComputeAxisDelta(direction, Mathf.Abs(m_verticalVelocity) * deltaTime);
            }

            if (delta != Vector2.zero)
            {
                m_rigidbody.MovePosition(m_rigidbody.position + delta);
            }
        }

        private Vector2 ComputeAxisDelta(Vector2 direction, float distance)
        {
            if (distance <= 0f)
                return Vector2.zero;

            int hitCount = m_rigidbody.Cast(direction, m_moveFilter, m_castResults, distance + m_stat.SkinWidth);
            for (int i = 0; i < hitCount; i++)
            {
                float allowedDistance = Mathf.Max(0f, m_castResults[i].distance - m_stat.SkinWidth);
                if (allowedDistance < distance)
                {
                    distance = allowedDistance;
                }
            }

            return direction * distance;
        }

        public void SetMoveInput(Vector2 input)
        {
            MoveInput = input;
            var ai = Owner.GetFeature<AIFeature>();

            if (!ai.CanAct)
                return;

            EActorState currentState = ai.CurrentState.GetState();
            if (currentState == EActorState.Attack)
            {
                Owner.SetActorDirection(input);
                m_horizontalVelocity = input.x * m_stat.MoveSpeed;
                return;
            }

            if (currentState == EActorState.Jump)
                return;

            ai.ChangeToMoveOrIdle(input);
        }

        public void Jump()
        {
            var ai = Owner.GetFeature<AIFeature>();
            if (m_coyoteTimer <= 0f || !ai.CanAct)
                return;

            m_coyoteTimer = 0f;
            m_verticalVelocity = m_stat.JumpForce;
            m_groundSensor.Disable(m_stat.GroundSensorDisableDuration);
            ai.ChangeStateIfNeeded(EActorState.Jump, m => new JumpState(m));
        }

        public void JumpCanceled()
        {
            var ai = Owner.GetFeature<AIFeature>();
            if (ai.CurrentState.GetState() == EActorState.Jump && m_verticalVelocity > 0f)
            {
                m_verticalVelocity *= m_stat.JumpCutMultiplier;
            }
        }

        public void Roll()
        {
            var ai = Owner.GetFeature<AIFeature>();
            if (m_rollCooldownTimer > 0f || !ai.CanAct)
                return;

            m_rollElapsed = 0f;
            m_rollCooldownTimer = m_stat.RollCooldown;
            m_verticalVelocity = 0f;
            m_horizontalVelocity = Owner.Direction.x * m_stat.RollSpeed;
            Owner.GetFeature<HitFeature>().SetInvincible(m_stat.RollInvincibleDuration);
            BattleManager.Instance.GetManagement<CameraManagement>()?.ZoomPulse(
                Owner.transform, m_stat.RollZoomAmount, m_stat.RollSlowTimeScale, m_stat.RollSlowDuration);
            ai.ChangeStateIfNeeded(EActorState.Roll, m => new RollState(m));
        }

        public void Move(Vector2 direction)
        {
            Owner.SetActorDirection(direction);
            m_horizontalVelocity = direction.x * m_stat.MoveSpeed;
        }

        public void StopMove()
        {
            m_horizontalVelocity = 0f;
        }

        public void ResetState()
        {
            m_horizontalVelocity = 0f;
            m_verticalVelocity = 0f;
            m_rollElapsed = 0f;
            m_rollCooldownTimer = 0f;
            m_wasGrounded = true;
            m_coyoteTimer = m_stat.CoyoteTime;
        }
    }
}
