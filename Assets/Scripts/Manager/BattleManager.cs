using System.Collections.Generic;
using UnityEngine;
using Management;

/// <summary>
/// 약식 모노 싱글톤 매니저
/// </summary>
public class BattleManager : MonoBehaviour
{
    private bool m_isInit = false;
    private static BattleManager m_instance;
    public static BattleManager Instance
    {
        get
        {
            if(m_instance == null)
            {
                var go = new GameObject($"[SingleTone] {nameof(BattleManager)}");
                m_instance = go.AddComponent<BattleManager>();
                DontDestroyOnLoad(go);
            }

            return m_instance;
        }
    }
    public static bool HasInstance() => m_instance != null;

    private readonly List<BaseManagement> m_managementList = new();

    public void Init()
    {
        if(m_isInit)
            return;

        m_managementList.Add(new InputManagement());
        m_managementList.Add(new ActorManagement());

        foreach (var management in m_managementList)
        {
            management.Init();
        }

        m_isInit = true;
    }

    public T GetManagement<T>() where T : BaseManagement
    {
        foreach (var management in m_managementList)
        {
            if (management is T typed)
            {
                return typed;
            }
        }

        return null;
    }

    private void Update()
    {
        foreach (var management in m_managementList)
        {
            management.Update(Time.deltaTime);
        }
    }
}
