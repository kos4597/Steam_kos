using System;
using System.Collections.Generic;
using UnityEngine;
public interface ISingleTone
{
    public void Init()
    { }

    public void Clear()
    { }
}
public abstract class MonoSingleTone<T> : MonoBehaviour, ISingleTone where T : MonoSingleTone<T>
{
    private static T s_Instance;

    public static T Instance
    {
        get
        {
            if (MonoSingleToneClearStack.IsQuitting)
                return null;
            
            if (s_Instance == null)
            {
                s_Instance = FindFirstObjectByType<T>();
                if (s_Instance != null)
                {
                    MonoSingleToneClearStack.Push(s_Instance);
                    DontDestroyOnLoad(s_Instance.transform.root.gameObject);
                }
            }

            if (s_Instance == null)
            {
                var go = new GameObject($"[SingleTone] {typeof(T).Name}");
                s_Instance = go.AddComponent<T>();
                if (s_Instance != null)
                {
                    s_Instance.Init();
                    MonoSingleToneClearStack.Push(s_Instance);
                    DontDestroyOnLoad(go);
                    
                    Debug.Log($"Create {typeof(T).Name} instance");
                }
            }
            

            return s_Instance;
        }
    }
    
    public static bool TryGetInstance(out T instance)
    {
        instance = null;
        if (MonoSingleToneClearStack.IsQuitting)
            return false;
        
        instance = s_Instance;
        return instance != null;
    }
    
    
    private bool m_IsInit = false;

    public void Init()
    {
        if (m_IsInit)
            return;
        
        Init_Internal();
        m_IsInit = true;
    }

    public void Clear()
    {
        if (!m_IsInit)
            return;

        m_IsInit = false;
        Clear_Internal();
        s_Instance = null;
    }

    protected abstract void Init_Internal();

    protected abstract void Clear_Internal();

    private void OnApplicationQuit()
    {
        MonoSingleToneClearStack.ClearAll();
    }
}

public static class MonoSingleToneClearStack
{
    private static readonly Stack<ISingleTone> s_ClearStack = new();
    public static bool IsQuitting { get; private set; }

    public static void Push(ISingleTone singleTone)
    {
        if (singleTone == null)
            return;

        s_ClearStack.Push(singleTone);
    }

    public static void ClearAll()
    {
        if (IsQuitting)
            return;

        IsQuitting = true;
        
        while (s_ClearStack.Count > 0)
        {
            try
            {
                s_ClearStack.Pop().Clear();
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString());
            }
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        s_ClearStack.Clear();
        IsQuitting = false;
    }
}