using UnityEngine;
using UnityEngine.InputSystem;

// This class only exists to manage the demo game.
// Its intended use is to quickly test the choice point system and use it when designing the map.
// It is not intended to be a long-term solution, but rather a temporary manager for testing and demonstrating the choice point system.

public class DemoGameManager : MonoBehaviour
{
    public static DemoGameManager Instance { get; private set; }

    [SerializeField] private PlayerCharacter _player;
    private ChoicePoint _currentChoicePoint;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ChoicePointManager.Instance.OnChoicePointReached += OnChoicePointReached;
    }

    private void OnChoicePointReached(ChoicePoint choicePoint)
    {
        _currentChoicePoint = choicePoint;
        Debug.Log($"\n=== CHOICE POINT REACHED: {choicePoint.ChoicePointName} ===");
        
        for (int i = 0; i < choicePoint.PathOptions.Count; i++)
        {
            Debug.Log($"Press {i + 1}: {choicePoint.PathOptions[i].targetPoint.ChoicePointName}");
        }
    }

    private void Update()
    {
        if (_currentChoicePoint == null)
            return;

        // Check for number key presses
        for (int i = 0; i < _currentChoicePoint.PathOptions.Count; i++)
        {
            if (Keyboard.current[Key.Digit1 + i].wasPressedThisFrame)
            {
                ExecuteChoice(i);
                break;
            }
        }
    }

    private void ExecuteChoice(int choiceIndex)
    {
        var option = _currentChoicePoint.PathOptions[choiceIndex];
        Debug.Log($"Moving to: {option.targetPoint.ChoicePointName}");

        Vector3 targetPos = option.targetPoint.transform.position;
        ICommand moveCommand = new MoveCommand(_player, targetPos);
        Debug.Log($"MoveCommand created successfully: {moveCommand != null}");
        moveCommand.Execute();

        _currentChoicePoint = null;
    }
}