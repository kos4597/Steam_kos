using System;
using Core.BT;
using Core.FSM;
using Enemy.States;

namespace Enemy
{
    public static class EnemyBehaviorTreeFactory
    {
        public static Node GetAttackIfInRangeAction(StateMachine<IEnemyStateContext> stateMachine, float attackRange)
        {
            return new Sequence(new Node[]
            {
                new ConditionNode(() => stateMachine.Owner.CanAttack && stateMachine.Owner.DistanceToPlayer <= attackRange),
                new ActionNode(() => ChangeStateIfNeeded(stateMachine, EActorState.Attack, () => new AttackState(stateMachine)))
            });
        }

        public static Node GetChaseIfInRangeAction(StateMachine<IEnemyStateContext> stateMachine, float detectionRange)
        {
            return new Sequence(new Node[]
            {
                new ConditionNode(() => stateMachine.Owner.DistanceToPlayer <= detectionRange),
                new ActionNode(() => ChangeStateIfNeeded(stateMachine, EActorState.Run, () => new ChaseState(stateMachine)))
            });
        }

        public static Node GetIdleFallbackAction(StateMachine<IEnemyStateContext> stateMachine)
        {
            return new ActionNode(() => ChangeStateIfNeeded(stateMachine, EActorState.Idle, () => new IdleState(stateMachine)));
        }

        private static NodeState ChangeStateIfNeeded(StateMachine<IEnemyStateContext> machine, EActorState targetState, Func<IState> factory)
        {
            if (machine.CurrentState == null || machine.CurrentState.GetState() != targetState)
            {
                machine.ChangeState(factory());
            }

            return NodeState.Success;
        }
    }
}
