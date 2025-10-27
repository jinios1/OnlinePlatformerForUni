using UnityEngine;
using UnityEngine.UI;

public class UIButtonSizeHighlight : MonoBehaviour
{
  
    [SerializeField] private float _sizeMultiplier = 1.1f;
    private Vector3 _initSize;

    private void Awake()
    {
        _initSize= transform.localScale;
        
    }
   public void ScaleUp()
    {
        transform.localScale = _initSize*_sizeMultiplier;
    }
    public void ScaleDown() 
    { 
    transform.localScale = _initSize;
    }
}
