using System.Collections.Generic;
using UnityEngine;
using Management;

/// <summary>
/// 약식 모노 싱글톤 매니저
/// </summary>
public class BattleManager : MonoSingleTone<BattleManager>
{       
    private readonly List<BaseManagement> m_managementList = new();

    protected override void Init_Internal()
    {
        m_managementList.Add(new InputManagement());
        m_managementList.Add(new ActorManagement());
        m_managementList.Add(new SpawnManagement());
        m_managementList.Add(new CameraManagement());

        foreach (var management in m_managementList)
        {
            management?.Init();
        }
    }

    protected override void Clear_Internal()
    {
        foreach(var management in m_managementList)
        {
            management?.Clear();
        }

        m_managementList.Clear();
    }
    public T GetManagement<T>() where T : BaseManagement
    {
        foreach (var management in m_managementList)
        {
            if (management is T typed)
                return typed;
        }

        return null;
    }

    private void Update()
    {
        foreach (var management in m_managementList)
        {
            management?.Update(Time.deltaTime);
        }
    }
}
