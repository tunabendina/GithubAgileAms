using UnityEngine;
using UnityEngine.InputSystem;

public class Pressable3dButton : MonoBehaviour
{
    public float pressDepth = 0.1f;
    public float pressSpeed = 10f;

    private Vector3 startPosition;
    private Vector3 targetPosition;

    void Start()
    {
        startPosition = transform.localPosition;
        targetPosition = startPosition;
    }

    void Update()
    {
        // Smooth movement
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            Time.deltaTime * pressSpeed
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

    void Press()
    {
        targetPosition = startPosition + Vector3.down * pressDepth;
    }

    void Release()
    {
        targetPosition = startPosition;
    }
}