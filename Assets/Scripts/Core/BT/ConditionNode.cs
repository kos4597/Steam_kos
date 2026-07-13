using System;

namespace Core.BT
{
    public class ConditionNode : Node
    {
        private readonly Func<bool> m_condition;

        public ConditionNode(Func<bool> condition)
        {
            m_condition = condition;
        }

        public override NodeState Evaluate()
        {
            return m_condition() ? NodeState.Success : NodeState.Failure;
        }
    }
}
