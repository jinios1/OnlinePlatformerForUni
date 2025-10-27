using UnityEngine;
using Unity.Netcode;

public class PlayerCursor : NetworkBehaviour
{
    private Camera _mainCamera;
    [SerializeField] private GameObject _aimPrefab;
    private Transform _cursorObject; // Cursor object reference, like a crosshair sprite
    private NetworkVariable<Vector3> _cursorPosition = new NetworkVariable<Vector3>(writePerm: NetworkVariableWritePermission.Owner);
    private PlayerInputScript _inputScript;
    private bool _isFacingRight = true;
 private float _sensivityController=100;
    private void Awake()
    {
        if (_mainCamera == null)
        {
            _mainCamera = Camera.main;
        }
    }

    private void Start()
    {
        if (!IsOwner)
        {
            return;
        }
        ControllerSensivitySlider.ValueChanged += OnPlayerPrefsChanged;
        GameObject cursorInstance = Instantiate(_aimPrefab, transform.position, Quaternion.identity);
        _cursorObject = cursorInstance.transform;
        OnPlayerPrefsChanged();
        PlayerComponentsManager componentsManager = GetComponent<PlayerComponentsManager>();
        if (componentsManager != null)
        {
            _inputScript = componentsManager.inputScript;
        }
        else
        {
            Debug.LogWarning("PlayerComponentsManager not found!");
        }
    }
    private void OnDisable()
    {
        ControllerSensivitySlider.ValueChanged -= OnPlayerPrefsChanged;
    }

    private void Update()
    {
        if (!IsOwner || _inputScript == null) return;

        UpdateCursorPosition();
        UpdatePlayerRotation();
    }

    private void UpdateCursorPosition()
    {
        if (_inputScript.IsMouseUsed())
        {
            // Get mouse position in screen space and convert it to world space
            Vector2 screenPosition = _inputScript.GetMousePosition();
            Vector3 worldPosition = _mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, Mathf.Abs(_mainCamera.transform.position.z - transform.position.z)));

            // Keep the cursor on the same plane as the player (avoid depth issues)
            worldPosition.z = transform.position.z;

            _cursorObject.position = worldPosition;
        }
        else
        {
            // For controller input, move cursor based on aim input
            Vector2 aimInput = _inputScript.GetControllerAim();
            Vector3 cursorWorldPosition = _cursorObject.position + new Vector3(aimInput.x, aimInput.y, 0) * Time.deltaTime * _sensivityController;

            // Keep the cursor within a reasonable distance from the player (clamp to certain bounds)
            cursorWorldPosition.x = Mathf.Clamp(cursorWorldPosition.x, transform.position.x - 20f, transform.position.x + 20f);
            cursorWorldPosition.y = Mathf.Clamp(cursorWorldPosition.y, transform.position.y - 20f, transform.position.y + 20f);

            _cursorObject.position = cursorWorldPosition;
        }

        // Synchronize cursor position across the network
        _cursorPosition.Value = _cursorObject.position;
    }

    public Vector3 GetAimPosition()
    {
        return _cursorPosition.Value;
    }

    private void UpdatePlayerRotation()
    {
        // Calculate the direction from the player to the cursor
        Vector3 cursorPosition = _cursorObject.position;
        bool shouldFaceRight = cursorPosition.x > transform.position.x;

        if (shouldFaceRight != _isFacingRight)
        {
            _isFacingRight = shouldFaceRight;
            float newYRotation = _isFacingRight ? 0f : 180f;

            // Rotate the player to face the cursor
            transform.rotation = Quaternion.Euler(0f, newYRotation, 0f);

            // Synchronize the player's rotation across the network
            UpdateRotationServerRpc(newYRotation);
        }
    }

    [ServerRpc]
    private void UpdateRotationServerRpc(float newYRotation)
    {
        UpdateRotationClientRpc(newYRotation);
    }

    private void OnPlayerPrefsChanged()
    {
        _sensivityController = PlayerPrefs.GetFloat("Sensivity", 200);
    }
    [ClientRpc]
    private void UpdateRotationClientRpc(float newYRotation)
    {
        if (!IsOwner)
        {
            transform.rotation = Quaternion.Euler(0f, newYRotation, 0f);
        }
    }
}
