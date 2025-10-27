using UnityEngine;

public class SwitchGUIButtonScript : MonoBehaviour
{
    [SerializeField] private GUIManager.MenuType switchInto;

    public virtual void SwitchGUI()
    {
        GUIManager.Instance.SwitchMenu(switchInto);
    }
}
