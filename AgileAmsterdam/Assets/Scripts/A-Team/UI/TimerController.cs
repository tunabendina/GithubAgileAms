using System.Collections;
using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.UIElements;
using FishNet; // Added namespace for FishNet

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

    public bool IsFinished { get; private set; } = false;

    [SerializeField] private bool _clockwise = true;

    private SimpleRingTimer _ring; 

    private void Awake()
    {

        _ring = new SimpleRingTimer
        {
            RingColor = _ringColor,
            Thickness = _thickness,
            Segments = _segments,
            StartAngle = _startAngle,
            Progress = _progress,
            Clockwise = _clockwise 
        };

        _ring.style.width = _ringWidth;
        _ring.style.height = _ringHeight;


        _uiDocument.rootVisualElement.Add(_ring);

        _ring.style.position = Position.Absolute;

        _ring.style.top = 10;    
        _ring.style.right = 10;   
        
        // Hide the ring by default so it doesn't show up early on the Host
        _ring.style.display = DisplayStyle.None;
    }

    private Coroutine timerRoutine;

    public void StartTimer()
    {
        // Prevent the timer from running on the Host/Server instance
        if (InstanceFinder.IsServerStarted)
        {
            return;
        }

        if (timerRoutine != null)
            StopCoroutine(timerRoutine);

        timerRoutine = StartCoroutine(TimerRoutine());
    }

    private IEnumerator TimerRoutine()
    {
        // Wait until the Host actually starts the game
        while (GameManager._instance == null || !GameManager._instance.IsGameStarted())
        {
            yield return null;
        }

        // Safety check: Ensure we actually have a connection
        if (InstanceFinder.ClientManager.Connection == null)
        {
            yield break;
        }

        // If you are NOT the actively chosen player for either team, permanently exit the timer update
        if (!GameManager._instance.IsActivePlayer(InstanceFinder.ClientManager.Connection.ClientId))
        {
            yield break;
        }

        IsFinished = false;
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

        _ring.Progress = 0f;
        _ring.MarkDirtyRepaint();

        IsFinished = true;
    }

    public void StopTimer()
    {
        if (timerRoutine != null)
        {
            StopCoroutine(timerRoutine);
            timerRoutine = null;
        }


        if (_ring != null)
        {
            _ring.style.display = DisplayStyle.None; 
            _ring.Progress = 1f; 
            _ring.MarkDirtyRepaint();
        }

        IsFinished = false; 
    }
}