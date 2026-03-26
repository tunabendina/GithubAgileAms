using UnityEngine;
using UnityEngine.UIElements;

public class HourglassUI : MonoBehaviour
{
    public UIDocument uiDocument;
    public float duration = 10f; // total time in seconds

    private VisualElement topSand;
    private VisualElement bottomSand;
    private float timeLeft;

    void Start()
    {
        var root = uiDocument.rootVisualElement;
        topSand = root.Q<VisualElement>("sandTop");
        bottomSand = root.Q<VisualElement>("sandBottom");

        // start timer full
        timeLeft = duration;

        // make sure initial values match USS
        topSand.style.height = Length.Percent(100f);
        bottomSand.style.height = Length.Percent(0f);
    }

    void Update()
    {
        if (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;

            float t = Mathf.Clamp01(timeLeft / duration); // 1 → 0

            // Update top and bottom sand heights
            topSand.style.height = Length.Percent(t * 100f);
            bottomSand.style.height = Length.Percent((1f - t) * 100f);
        }
    }
}