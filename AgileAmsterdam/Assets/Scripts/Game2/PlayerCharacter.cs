using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _targetReachThreshold = 0.1f;
    private Vector3 _targetPosition;
    private bool _isMoving = false;
    

    public void MoveTo(Vector3 targetPosition)
    {
        _targetPosition = targetPosition;
        _isMoving = true;
    }

    private void Update()
    {
        if (!_isMoving)
            return;

        // Move towards the target.
        // This is a temporary implementation and should be replacing with bike movement
        transform.position = Vector3.MoveTowards(
            transform.position,
            _targetPosition,
            _moveSpeed * Time.deltaTime
        );

        // Check if we reached the target
        if (Vector3.Distance(transform.position, _targetPosition) < _targetReachThreshold)
        {
            _isMoving = false;
        }
    }

    public bool IsMoving => _isMoving;
}
