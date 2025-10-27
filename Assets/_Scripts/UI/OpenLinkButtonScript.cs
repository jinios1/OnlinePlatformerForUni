using UnityEngine;

public class OpenLinkButtonScript : MonoBehaviour
{
    [SerializeField] private string _link;
   public void OpenLink()
    {
        Application.OpenURL(_link);
    }
}
