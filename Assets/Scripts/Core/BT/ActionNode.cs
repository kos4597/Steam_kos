using System;

namespace Core.BT
{
    public class ActionNode : Node
    {
        private readonly Func<NodeState> m_action;

        public ActionNode(Func<NodeState> action)
        {
            m_action = action;
        }

        public override NodeState Evaluate()
        {
            return m_action();
        }
    }
}
