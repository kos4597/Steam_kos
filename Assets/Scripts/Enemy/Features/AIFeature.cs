using Actor;
using Core.FSM;
using Enemy.States;

namespace Enemy
{
    public class AIFeature : FeatureBase
    {
        private readonly ActorMonster m_monster;
        private StateMachine<IEnemyStateContext> m_stateMachine;

        public IState CurrentState => m_stateMachine.CurrentState;

        public AIFeature(ActorMonster owner) : base(owner)
        {
            m_monster = owner;
        }

        public override void Init()
        {
            m_stateMachine = new StateMachine<IEnemyStateContext>(m_monster);
            BuildFSM();
            ChangeState(EActorState.Idle);
        }

        private void BuildFSM()
        {
            m_stateMachine.AddState(new IdleState(m_stateMachine));
            m_stateMachine.AddState(new ChaseState(m_stateMachine));
            m_stateMachine.AddState(new AttackState(m_stateMachine));
            m_stateMachine.AddState(new HitState(m_stateMachine));
            m_stateMachine.AddState(new DeadState(m_stateMachine));
        }

        public void ChangeState(EActorState state, bool forceReenter = false)
        {
            m_stateMachine.ChangeState(state, forceReenter);
        }

        public override void UpdateFeature(float deltaTime)
        {
            m_monster.TickAttackCooldown(deltaTime);

            EActorState currentState = CurrentState?.GetState() ?? EActorState.None;
            if (m_monster.Data != null && currentState != EActorState.Hit && currentState != EActorState.Attack && currentState != EActorState.Dead)
            {
                DecideState();
            }

            m_stateMachine.Update();
        }

        private void DecideState()
        {
            MonsterData data = m_monster.Data;

            if (m_monster.CanAttack && m_monster.DistanceToPlayer <= data.AttackRange)
            {
                ChangeState(EActorState.Attack);
            }
            else if (m_monster.DistanceToPlayer <= data.DetectionRange)
            {
                ChangeState(EActorState.Run);
            }
            else
            {
                ChangeState(EActorState.Idle);
            }
        }
    }
}
