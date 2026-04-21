using UnityEngine;
using Unity.Cinemachine;

public class SwitchToStaticCameraAtEnd : MonoBehaviour
{
    [SerializeField] private CinemachineSplineDolly dolly;
    [SerializeField] private CinemachineCamera dollyCamera;
    [SerializeField] private CinemachineCamera staticCamera;

    public float endPosition = 1f;
    public float tolerance = 0.001f;
    private bool _switched = false;
    void Update()
    {
        if (dolly.CameraPosition >= endPosition - tolerance && !_switched)
        {
            dollyCamera.gameObject.SetActive(false);
            staticCamera.gameObject.SetActive(true);
            _switched = true;
        }
    }
}