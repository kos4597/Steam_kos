using System.Collections.Generic;

namespace Core.BT
{
    public class Selector : Node
    {
        private readonly IReadOnlyList<Node> m_children;

        public Selector(IReadOnlyList<Node> children)
        {
            m_children = children;
        }

        public override NodeState Evaluate()
        {
            foreach (var child in m_children)
            {
                var result = child.Evaluate();
                if (result != NodeState.Failure)
                {
                    return result;
                }
            }

            return NodeState.Failure;
        }
    }
}
