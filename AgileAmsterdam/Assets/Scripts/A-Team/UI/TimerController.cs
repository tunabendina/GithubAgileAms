using System.Collections;
using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.UIElements;

public class TimerController : MonoBehaviour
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
    [SerializeField] private float _startDelay = 2f;

    public bool isFinished { get; private set; } = false;

    // Toggle added here!
    [SerializeField] private bool _clockwise = true;

    private SimpleRingTimer _ring; // created in code since UI toolkit doesnt have a built-in ring timer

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

        _ring.style.position = Position.Absolute;

        _ring.style.top = 10;     // distance from top
        _ring.style.right = 10;   // distance from right


    }

    private Coroutine timerRoutine;

    public void StartTimer()
    {
        // Stop previous timer if running
        if (timerRoutine != null)
            StopCoroutine(timerRoutine);

        timerRoutine = StartCoroutine(TimerRoutine());
    }

    private IEnumerator TimerRoutine()
    {
        isFinished = false;
        // Optional: hide ring during delay
        _ring.style.display = DisplayStyle.None;

        yield return new WaitForSeconds(_startDelay);

        _ring.style.display = DisplayStyle.Flex;

        float elapsed = 0f;

        while (elapsed < _duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(1f - (elapsed / _duration));

            _ring.Progress = progress;
            _ring.MarkDirtyRepaint();

            yield return null;
        }

        // Ensure it's fully empty at the end
        _ring.Progress = 0f;
        _ring.MarkDirtyRepaint();

        isFinished = true;
    }
}