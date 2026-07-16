using UnityEngine;

public class UIManager : MonoSingleTone<UIManager>
{
    protected override void Init_Internal()
    {
        
    }

    protected override void Clear_Internal()
    {
        
    }

    public void OpenUI(GameObject obj)
    {
        if(obj == null)
            return;

        obj.SetActive(true);
    }

    public void CloseUI(GameObject obj)
    {
        if(obj == null)
            return;

        obj.SetActive(false);
    }
}
