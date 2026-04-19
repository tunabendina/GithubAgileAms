using UnityEngine;
using UnityEngine.UIElements;

public class SimpleRingTimer : VisualElement
{
    // Constants for default values and constraints
    private const float DefaultProgress = 1f;
    private const float DefaultThickness = 10f;
    private const int DefaultSegments = 60;
    private const float DefaultStartAngle = -90f;
    private const float DefaultFullCircle = 360f;
    private const bool DefaultClockwise = true;

    private const int MinSegments = 3;
    private const float MinThickness = 0f;
    private const float MinFullCircle = 0f;
    private float _outerRadiusDividedBy2 = 2f;

    // Backing fields
    private float _progress = DefaultProgress;
    private Color _ringColor = Color.green;
    private float _thickness = DefaultThickness;
    private int _segments = DefaultSegments;
    private float _startAngle = DefaultStartAngle;
    private float _fullCircle = DefaultFullCircle;
    private bool _clockwise = DefaultClockwise;

    public float Progress
    {
        get => _progress;
        set
        {
            _progress = Mathf.Clamp01(value);
            MarkDirtyRepaint();
        }
    }

    public Color RingColor
    {
        get => _ringColor;
        set
        {
            _ringColor = value;
            MarkDirtyRepaint();
        }
    }

    public float Thickness
    {
        get => _thickness;
        set
        {
            _thickness = Mathf.Max(MinThickness, value);
            MarkDirtyRepaint();
        }
    }

    public int Segments
    {
        get => _segments;
        set
        {
            _segments = Mathf.Max(MinSegments, value);
            MarkDirtyRepaint();
        }
    }

    public float StartAngle
    {
        get => _startAngle;
        set
        {
            _startAngle = value;
            MarkDirtyRepaint();
        }
    }

    public float FullCircle
    {
        get => _fullCircle;
        set
        {
            _fullCircle = Mathf.Max(MinFullCircle, value);
            MarkDirtyRepaint();
        }
    }

    public bool Clockwise
    {
        get => _clockwise;
        set
        {
            if (_clockwise != value)
            {
                _clockwise = value;
                MarkDirtyRepaint();
            }
        }
    }

    public SimpleRingTimer()
    {
        generateVisualContent += Draw;
    }

    private void Draw(MeshGenerationContext ctx)
    {
        var painter = ctx.painter2D;
        Vector2 center = contentRect.center;

        float outerRadius = contentRect.width / _outerRadiusDividedBy2;
        float innerRadius = outerRadius - _thickness;

        // Multiply by -1 if we want to draw counter-clockwise
        float directionMultiplier = _clockwise ? 1f : -1f;
        float angleMax = _progress * _fullCircle * directionMultiplier;

        painter.fillColor = _ringColor;
        painter.BeginPath();

        // OUTER ARC
        for (int i = 0; i <= _segments; i++)
        {
            float t = (float)i / _segments;
            float angle = Mathf.Deg2Rad * (t * angleMax + _startAngle);

            Vector2 point = new Vector2(
                center.x + Mathf.Cos(angle) * outerRadius,
                center.y + Mathf.Sin(angle) * outerRadius
            );

            if (i == 0) painter.MoveTo(point);
            else painter.LineTo(point);
        }

        // INNER ARC (reverse)
        for (int i = _segments; i >= 0; i--)
        {
            float t = (float)i / _segments;
            float angle = Mathf.Deg2Rad * (t * angleMax + _startAngle);

            Vector2 point = new Vector2(
                center.x + Mathf.Cos(angle) * innerRadius,
                center.y + Mathf.Sin(angle) * innerRadius
            );

            painter.LineTo(point);
        }

        painter.ClosePath();
        painter.Fill();
    }
}