using UnityEngine;

public class BattleSceneController : SceneController
{
    protected override void Awake()
    {
        base.Awake();
        BattleManager.Instance.Init();
    }

    protected override void Start()
    {
        base.Start();
    }
}
