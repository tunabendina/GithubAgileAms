using UnityEngine;
using UnityEngine.UIElements;

public class SimpleRingTimerController : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private float duration = 10f;
    [SerializeField] private Color ringColor = Color.green;
    [SerializeField] private float thickness = 10f;
    [SerializeField] private float startAngle = -90f;
    [SerializeField] private int segments = 60;
    [SerializeField] private float progress = 1f;
    [SerializeField] private int ringWidth = 120;
    [SerializeField] private int ringHeight = 120;

    // Toggle added here!
    [SerializeField] private bool clockwise = true;

    private SimpleRingTimer ring; // created in code since UI toolkit doesnt have a built-in ring timer

    private float elapsed = 0f;

    void Start()
    {
        // Create the ring in code
        ring = new SimpleRingTimer
        {
            RingColor = ringColor,
            Thickness = thickness,
            Segments = segments,
            StartAngle = startAngle,
            Progress = progress,
            Clockwise = clockwise // Apply the setting here
        };

        ring.style.width = ringWidth;
        ring.style.height = ringHeight;

        // Add to the UI root
        uiDocument.rootVisualElement.Add(ring);
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(1f - (elapsed / duration));

        // Update the ring
        ring.Progress = progress;
    }
}