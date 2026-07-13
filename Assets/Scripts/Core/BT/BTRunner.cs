namespace Core.BT
{
    public class BTRunner
    {
        private Node m_root;

        public void SetRoot(Node root)
        {
            m_root = root;
        }

        public void Tick()
        {
            m_root?.Evaluate();
        }
    }
}
