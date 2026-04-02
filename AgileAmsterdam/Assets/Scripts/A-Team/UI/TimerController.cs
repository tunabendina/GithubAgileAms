using UnityEngine;
using UnityEngine.UIElements;

public class SimpleRingTimerController : MonoBehaviour
{
    [SerializeField] private UIDocument _uiDocument;
    [SerializeField] private float _duration = 10f;
    [SerializeField] private Color _ringColor = Color.green;
    [SerializeField] private float _thickness = 10f;
    [SerializeField] private float _startAngle = -90f;
    [SerializeField] private int _segments = 60;
    [SerializeField] private float _progress = 1f;
    [SerializeField] private int _ringWidth = 120;
    [SerializeField] private int _ringHeight = 120;

    // Toggle added here!
    [SerializeField] private bool _clockwise = true;

    private SimpleRingTimer _ring; // created in code since UI toolkit doesnt have a built-in ring timer

    private float _elapsed = 0f;

    private void Start()
    {
        // Create the ring in code
        _ring = new SimpleRingTimer
        {
            RingColor = _ringColor,
            Thickness = _thickness,
            Segments = _segments,
            StartAngle = _startAngle,
            Progress = _progress,
            Clockwise = _clockwise // Apply the setting here
        };

        _ring.style.width = _ringWidth;
        _ring.style.height = _ringHeight;

        // Add to the UI root
        _uiDocument.rootVisualElement.Add(_ring);
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(1f - (_elapsed / _duration));

        // Update the ring
       _ring.Progress = progress;
    }
}