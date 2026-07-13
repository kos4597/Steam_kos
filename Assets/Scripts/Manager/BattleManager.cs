using UnityEngine;

/// <summary>
/// 약식 모노 싱글톤 매니저
/// </summary>
public class BattleManager : MonoBehaviour
{    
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
}
