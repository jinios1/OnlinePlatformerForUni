using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CinemachineResetter : MonoBehaviour
{

    private CinemachineVirtualCamera _cinemachine;
    private void Awake()
    {
        _cinemachine = GetComponent<CinemachineVirtualCamera>();
    }

    private void OnDisable()
    {
        _cinemachine.GetComponentInChildren<CinemachineBasicMultiChannelPerlin>().m_AmplitudeGain = 0;
        _cinemachine.GetComponentInChildren<CinemachineBasicMultiChannelPerlin>().m_FrequencyGain = 0;
    }
    private void OnEnable()
    {
        _cinemachine.GetComponentInChildren<CinemachineBasicMultiChannelPerlin>().m_AmplitudeGain = 0;
        _cinemachine.GetComponentInChildren<CinemachineBasicMultiChannelPerlin>().m_FrequencyGain = 0;
    }
}
