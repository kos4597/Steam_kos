namespace Actor
{
    public abstract class FeatureBase
    {
        protected ActorBase Owner { get; }

        protected FeatureBase(ActorBase owner)
        {
            Owner = owner;
        }

        public virtual void Init() { }
        public virtual void UpdateFeature(float deltaTime) { }
        public virtual void FixedUpdateFeature(float deltaTime) { }
    }
}
