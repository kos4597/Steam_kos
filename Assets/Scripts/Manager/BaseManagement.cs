namespace Management
{
    public abstract class BaseManagement
    {
        public abstract void Init();
        public abstract void Update(float deltaTime);
        public abstract void Clear();

        public abstract void Reset();
    }
}
