using System;
using System.Collections;
using UnityEngine;

public class UIMenu : MonoBehaviour
{
    public GameObject MenuParent;

    public GUIManager.MenuType Key;

    public event Action<bool> MenuActiveState;

    private Vector3 _initPos;

    [SerializeField] private float _animationTime = 0.5f;

    [SerializeField] private AnimationCurve _animationCurve;
    private void Awake()
    {
        _initPos=MenuParent.transform.localPosition;
    }
    private IEnumerator SlideIn()
    {
        Vector3 position = _initPos-800f*Vector3.up;

        for (float time = 0; time < _animationTime; time += Time.deltaTime)
        {
            MenuParent.transform.localPosition=Vector3.LerpUnclamped(position, _initPos,_animationCurve.Evaluate( time/_animationTime));
            yield return null;
        }
        MenuParent.transform.localPosition=_initPos;
    }
    public virtual void EnableMenu()
    {
        MenuParent.SetActive(true);
        MenuActiveState?.Invoke(true);
        StartCoroutine(SlideIn());
    }
    public virtual void DisableMenu() 
    { 
        MenuParent?.SetActive(false);
        MenuActiveState?.Invoke(false);
    }
}
