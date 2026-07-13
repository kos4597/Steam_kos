using System.Collections.Generic;

namespace Core.BT
{
    public class Sequence : Node
    {
        private readonly IReadOnlyList<Node> m_children;

        public Sequence(IReadOnlyList<Node> children)
        {
            m_children = children;
        }

        public override NodeState Evaluate()
        {
            foreach (var child in m_children)
            {
                var result = child.Evaluate();
                if (result != NodeState.Success)
                {
                    return result;
                }
            }

            return NodeState.Success;
        }
    }
}
