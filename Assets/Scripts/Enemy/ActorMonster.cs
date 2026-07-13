using Actor;
using Core.BT;
using Core.FSM;
using Enemy.States;
using UnityEngine;

namespace Enemy
{
    public class ActorMonster : ActorBase, IEnemyStateContext
    {
        [SerializeField] private Transform m_target;
        [SerializeField] private MonsterData m_data;

        public float DistanceToPlayer =>
            m_target == null ? float.MaxValue : Vector2.Distance(transform.position, m_target.position);

        private StateMachine<IEnemyStateContext> m_stateMachine;
        private BTRunner m_btRunner;

        protected override void Awake()
        {
            base.Awake();
            m_stateMachine = new StateMachine<IEnemyStateContext>(this);
            m_stateMachine.ChangeState(new IdleState(m_stateMachine));

            m_btRunner = new BTRunner();
            m_btRunner.SetRoot(new Selector(new Node[]
            {
                EnemyBehaviorTreeFactory.GetChaseIfInRangeAction(m_stateMachine, m_data.DetectionRange),
                EnemyBehaviorTreeFactory.GetIdleFallbackAction(m_stateMachine)
            }));
        }

        private void Update()
        {
            m_btRunner.Tick();
            m_stateMachine.Update();
        }
    }
}
