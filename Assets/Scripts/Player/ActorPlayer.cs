using System;
using Actor;
using Core.FSM;
using Management;
using Player.States;
using UnityEngine;

namespace Player
{
    public class ActorPlayer : ActorBase, IPlayerStateContext, IInputActor
    {
        [SerializeField] private PlayerStatSO m_stat;

        [SerializeField] private Rigidbody2D m_rigidbody;
        [SerializeField] private LayerMask m_collisionLayer;

        [SerializeField] private Sensor m_groundSensor;

        [SerializeField] private LayerMask m_enemyLayer;

        public Vector2 MoveInput { get; private set; }

        private StateMachine<IPlayerStateContext> m_stateMachine;
        private ContactFilter2D m_moveFilter;
        private readonly RaycastHit2D[] m_castResults = new RaycastHit2D[4];

        private float m_horizontalVelocity;
        private float m_verticalVelocity;

        private bool m_wasGrounded = true;
        private float m_attackElapsed;
        private int m_comboStep;
        private float m_timeSinceAttackInput;
        private float m_rollElapsed;
        private float m_rollCooldownTimer;
        private float m_coyoteTimer;

        private bool IsGrounded => m_groundSensor.IsDetected;

        protected override void Awake()
        {
            base.Awake();
            m_stateMachine = new StateMachine<IPlayerStateContext>(this);
            m_stateMachine.ChangeState(new IdleState(m_stateMachine));

            m_moveFilter = new ContactFilter2D();
            m_moveFilter.SetLayerMask(m_collisionLayer);
            m_moveFilter.useTriggers = false;

            m_rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;

            Physics2D.queriesStartInColliders = false;
        }

        private void Start()
        {
            BattleManager.Instance.GetManagement<InputManagement>()?.RegisterInputActor(this);
        }

        private void OnDisable()
        {
            BattleManager.Instance.GetManagement<InputManagement>()?.UnregisterInputActor(this);
        }

        private void Update()
        {
            m_stateMachine.Update();

            m_timeSinceAttackInput += Time.deltaTime;

            if (m_rollCooldownTimer > 0f)
            {
                m_rollCooldownTimer -= Time.deltaTime;
            }

            if (m_stateMachine.CurrentState.GetState() == EActorState.Attack)
            {
                m_attackElapsed += Time.deltaTime;
                if (m_attackElapsed >= m_stat.AttackMaxDuration)
                {
                    ChangeToMoveOrIdle();
                }
            }
            else
            {
                m_attackElapsed = 0f;
            }

            if (m_stateMachine.CurrentState.GetState() == EActorState.Roll)
            {
                m_rollElapsed += Time.deltaTime;
                if (m_rollElapsed >= m_stat.RollDuration)
                {
                    ChangeToMoveOrIdle();
                }
            }

            if (m_stateMachine.CurrentState.GetState() == EActorState.Jump && m_verticalVelocity <= 0f)
            {
                ChangeStateIfNeeded(EActorState.Fall, m => new FallState(m));
            }

            bool grounded = IsGrounded;
            if (grounded && !m_wasGrounded)
            {
                if (Mathf.Abs(MoveInput.x) <= 0f)
                {
                    m_horizontalVelocity = 0f;
                }

                EActorState currentState = m_stateMachine.CurrentState.GetState();
                if (currentState == EActorState.Jump || currentState == EActorState.Fall)
                {
                    ChangeToMoveOrIdle();
                }
            }
            else if (!grounded && m_wasGrounded)
            {
                EActorState currentState = m_stateMachine.CurrentState.GetState();
                if (currentState == EActorState.Idle || currentState == EActorState.Run)
                {
                    ChangeStateIfNeeded(EActorState.Fall, m => new FallState(m));
                }
            }
            m_wasGrounded = grounded;

            if (grounded)
            {
                m_coyoteTimer = m_stat.CoyoteTime;
            }
            else if (m_coyoteTimer > 0f)
            {
                m_coyoteTimer -= Time.deltaTime;
            }
        }

        private void FixedUpdate()
        {
            if (m_stateMachine.CurrentState.GetState() != EActorState.Roll)
            {
                if (!IsGrounded)
                {
                    m_verticalVelocity = Mathf.Max(m_verticalVelocity - m_stat.Gravity * Time.fixedDeltaTime, -m_stat.MaxFallSpeed);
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
                delta += ComputeAxisDelta(direction, Mathf.Abs(m_horizontalVelocity) * Time.fixedDeltaTime);
            }

            if (m_verticalVelocity != 0f)
            {
                Vector2 direction = m_verticalVelocity > 0f ? Vector2.up : Vector2.down;
                delta += ComputeAxisDelta(direction, Mathf.Abs(m_verticalVelocity) * Time.fixedDeltaTime);
            }

            if (delta != Vector2.zero)
            {
                m_rigidbody.MovePosition(m_rigidbody.position + delta);
            }
        }

        private Vector2 ComputeAxisDelta(Vector2 direction, float distance)
        {
            if (distance <= 0f)
            {
                return Vector2.zero;
            }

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

            if (m_stateMachine.CurrentState.GetState() == EActorState.Roll)
            {
                return;
            }

            if (m_stateMachine.CurrentState.GetState() == EActorState.Attack)
            {
                m_horizontalVelocity = input.x * m_stat.MoveSpeed;
                return;
            }

            if (m_stateMachine.CurrentState.GetState() == EActorState.Jump)
            {
                return;
            }

            ChangeToMoveOrIdle();
        }

        public void Jump()
        {
            if (m_coyoteTimer <= 0f || m_stateMachine.CurrentState.GetState() == EActorState.Roll)
            {
                return;
            }

            m_coyoteTimer = 0f;
            m_verticalVelocity = m_stat.JumpForce;
            m_groundSensor.Disable(m_stat.GroundSensorDisableDuration);
            ChangeStateIfNeeded(EActorState.Jump, m => new JumpState(m));
        }

        public void JumpCanceled()
        {
            if (m_stateMachine.CurrentState.GetState() == EActorState.Jump && m_verticalVelocity > 0f)
            {
                m_verticalVelocity *= m_stat.JumpCutMultiplier;
            }
        }

        public void Attack()
        {
            if (m_stateMachine.CurrentState.GetState() == EActorState.Roll)
            {
                return;
            }

            if (m_timeSinceAttackInput < m_stat.AttackInputCooldown)
            {
                return;
            }

            m_comboStep = m_timeSinceAttackInput <= m_stat.ComboResetTime
                ? m_comboStep % m_stat.AttackComboCount + 1
                : 1;
            m_timeSinceAttackInput = 0f;
            m_attackElapsed = 0f;

            m_stateMachine.ChangeState(new AttackState(m_stateMachine, m_comboStep));
        }

        public void Roll()
        {
            if (m_rollCooldownTimer > 0f || m_stateMachine.CurrentState.GetState() == EActorState.Roll)
            {
                return;
            }

            m_rollElapsed = 0f;
            m_rollCooldownTimer = m_stat.RollCooldown;
            m_verticalVelocity = 0f;
            m_horizontalVelocity = Direction.x * m_stat.RollSpeed;
            ChangeStateIfNeeded(EActorState.Roll, m => new RollState(m));
        }

        public void OnAttackHit()
        {
            var center = (Vector2)transform.position + new Vector2(Direction.x * m_stat.AttackRange, 0f);
            var hits = Physics2D.OverlapBoxAll(center, m_stat.AttackSize, 0f, m_enemyLayer);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<ActorBase>(out var actor))
                {
                    actor.TakeDamage(m_stat.AttackDamage);
                }
            }
        }

        public void OnAttackFinished()
        {
            ChangeToMoveOrIdle();
        }

        public void Move(Vector2 direction)
        {
            SetActorDirection(direction);
            m_horizontalVelocity = direction.x * m_stat.MoveSpeed;
        }

        private void ChangeToMoveOrIdle()
        {
            if (Mathf.Abs(MoveInput.x) > 0f)
            {
                ChangeStateIfNeeded(EActorState.Run, m => new MoveState(m));
            }
            else
            {
                m_horizontalVelocity = 0f;
                ChangeStateIfNeeded(EActorState.Idle, m => new IdleState(m));
            }
        }

        private void ChangeStateIfNeeded(EActorState targetState, Func<StateMachine<IPlayerStateContext>, IState> factory)
        {
            if (m_stateMachine.CurrentState == null || m_stateMachine.CurrentState.GetState() != targetState)
            {
                m_stateMachine.ChangeState(factory(m_stateMachine));
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (m_stat == null)
            {
                return;
            }

            Gizmos.color = Color.red;
            Vector2 center = (Vector2)transform.position + new Vector2(Direction.x * m_stat.AttackRange, 0f);
            Gizmos.DrawWireCube(center, m_stat.AttackSize);
        }
    }
}
