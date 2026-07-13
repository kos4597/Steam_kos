using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneController : SceneController
{
    protected override void Awake()
    {
        base.Awake();
        BattleManager.Instance.Init();
    }

    protected override void Start()
    {
        base.Start();
        SceneManager.LoadScene("Battle");
    }


}
