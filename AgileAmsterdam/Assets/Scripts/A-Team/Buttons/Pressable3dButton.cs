using UnityEngine;
using UnityEngine.InputSystem;

public class Pressable3dButton : MonoBehaviour
{
    [SerializeField] private float _pressDepth = 0.1f;
    [SerializeField] private float _pressSpeed = 10f;

    private Vector3 _startPosition;
    private Vector3 _targetPosition;

    private void Start()
    {
        _startPosition = transform.localPosition;
        _targetPosition = _startPosition;
    }

    private void Update()
    {
        // Smooth movement
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            _targetPosition,
            Time.deltaTime * _pressSpeed
        );

        // Detect click
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    Press();
                }
            }
        }

        // Release when mouse released
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Release();
        }
    }

    private void Press()
    {
        _targetPosition = _startPosition + Vector3.down * _pressDepth;
    }

    private void Release()
    {
        _targetPosition = _startPosition;
    }
}