using UnityEngine;

public class InputIconResetRotation : MonoBehaviour
{
    private Quaternion _initRotation;

    private void Awake()
    {
        _initRotation = transform.rotation;
    }
    void Update()
    {
        transform.rotation = _initRotation;
    }
}
