using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _targetReachThreshold = 0.1f;

    private Vector3 _targetPosition;

    private IState _state;

    private void Start()
    {
        SetState(new PlayerIdleState(this));
    }

    public void SetState(IState newState)
    {
        _state?.Exit();
        _state = newState;
        _state.Enter();
    }

    public void MoveTo(Vector3 target)
    {
        SetState(new PlayerMovingState(this, target));
    }

    private void Update()
    {
        _state?.Update();
    }

    // expose only what states need
    public float MoveSpeed => _moveSpeed;
    public float Threshold => _targetReachThreshold;

    public Vector3 TargetPosition
    {
        get => _targetPosition;
        set => _targetPosition = value;
    }
}