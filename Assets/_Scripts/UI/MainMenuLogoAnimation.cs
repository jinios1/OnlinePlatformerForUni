using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuLogoAnimation : MonoBehaviour
{
    [SerializeField] private float _StartDelay=2f;
    [SerializeField] private float _AnimationSpeed=1;
    [SerializeField] private float _sinOffset = 35f;
    [SerializeField] private float _Offset=15;
    private float timer = 0;

    private bool Playing = false;
    private bool _goingUp;
    private List<RectTransform> Letters = new List<RectTransform>();

    private List<Vector2> _initPositions=new List<Vector2>();

    private Animator _animator;

    public event Action AnimationStarted;

    [SerializeField] private float _transitionTime=1f;
    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    private void Start()
    {
        StartCoroutine(StartAnimationDelay());
       for (int i = 0; i < transform.childCount; i++)
        {
            Letters.Add(transform.GetChild(i).GetComponent<RectTransform>());
          
            _initPositions.Add(Letters[i].localPosition);
        }
    }
    private IEnumerator Transition()
    {
       
        float timer = 0;
        List<Vector3> currentPositions = new List<Vector3>();
        for(int i = 0; i < Letters.Count; i++)
        {
            currentPositions.Add(Letters[i].localPosition);
        }
        for (float time=0;time<=_transitionTime;time+=Time.deltaTime)
        for (int i = 0; i < Letters.Count; i++)
        {

                Letters[i].localPosition = Vector3.Lerp(currentPositions[i], new Vector3(_initPositions[i].x, _initPositions[i].y + _Offset * math.sin(timer * _AnimationSpeed + i * _sinOffset), 0),time/_transitionTime);
            yield return null;

        }
        for (int i = 0;i < _initPositions.Count; i++)
        {
            Letters[i].localPosition =  new Vector3(_initPositions[i].x, _initPositions[i].y + _Offset * math.sin(timer * _AnimationSpeed + i * _sinOffset), 0);
        }
        Playing = true;
    }
    private IEnumerator StartAnimationDelay()
    {
        yield return new WaitForSecondsRealtime(_StartDelay);
       
        AnimationStarted?.Invoke();
        _animator.enabled = false;
        StartCoroutine(Transition());
    }
    void Update()
    {
        if (!Playing) return;
        timer += Time.deltaTime;
        for (int i = 0; i < Letters.Count; i++)
        {
           
            Letters[i].localPosition = new Vector3(_initPositions[i].x,_initPositions[i].y+ _Offset*math.sin(timer*_AnimationSpeed+i*_sinOffset),0);

        }
    }
}
