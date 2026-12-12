
using UnityEngine;
using UnityEngine.EventSystems;


    
public class CustomStandaloneInputModule : StandaloneInputModule
{

    public PointerEventData GetPointerData(int a_mousePointerId)
    {
        return m_PointerData[a_mousePointerId];
    }

    public bool GetPointerEventData(int a_mousePointerId, out PointerEventData pointerData, bool bCreate)
    {
        return GetPointerData(a_mousePointerId, out pointerData, bCreate);
    }

    public PointerEventData PointerEventDataLeft()
    {

        if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
        {
            return m_PointerData[0];
        }
        else
        {
            return m_PointerData[kMouseLeftId];
        }
    }

}
