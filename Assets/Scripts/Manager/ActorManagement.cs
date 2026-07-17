using System;
using System.Collections.Generic;
using Actor;

namespace Management
{
    public class ActorManagement : BaseManagement
    {
        public event Action<ActorBase> OnActorDead;
        public event Action<ActorBase> OnActorHit;
        public event Action<ActorBase> OnActorRevive;

        private readonly Dictionary<string, ActorBase> m_actorDic = new();

        public override void Init() { }

        public override void Update(float deltaTime) { }

        public override void Clear()
        {
            m_actorDic.Clear();
        }

        public override void Reset()
        {
            Clear();
        }

        public void RegisterActor(string key, ActorBase actor)
        {
            m_actorDic[key] = actor;
        }

        public void UnregisterActor(string key)
        {
            m_actorDic.Remove(key);
        }

        public ActorBase GetActor(string key)
        {
            return m_actorDic.TryGetValue(key, out var actor) ? actor : null;
        }

        public void NotifyActorDead(ActorBase actor)
        {
            OnActorDead?.Invoke(actor);
        }

        public void NotifyActorHit(ActorBase actor)
        {
            OnActorHit?.Invoke(actor);
        }

        public void NotifyActorRevive(ActorBase actor)
        {
            OnActorRevive?.Invoke(actor);
        }
    }
}
