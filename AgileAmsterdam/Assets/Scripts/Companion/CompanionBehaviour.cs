using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class CompanionBehaviour : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _companionAgent;
    [SerializeField] private Transform[] _seatingTransforms;
    [SerializeField] private Animator _animator;
    [SerializeField] private AudioSource _footstepAudio;
    [SerializeField] private AudioClip[] _footstepClips;

    [SerializeField] private float waitTime = 3f;
    [SerializeField] private float arrivalDistance = 0.5f;
    [SerializeField] private float rotateSpeed = 5f;

    private int currentIndex = 0;
    private bool isWaiting = false;
    private bool hasArrived = false;

    private void Start()
    {
        if (_companionAgent == null)
        {
            _companionAgent = GetComponent<NavMeshAgent>();
        }
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }
        if (_seatingTransforms == null || _seatingTransforms.Length == 0)
        {
            Debug.LogWarning("Geen seating transforms ingesteld.");
            return;
        }

        _companionAgent.stoppingDistance = arrivalDistance;
        _companionAgent.updateRotation = true;

        MoveToSeatingPosition();
    }


    public void OnFootstep()
    {
        int index = Random.Range(0, _footstepClips.Length);
        _footstepAudio.PlayOneShot(_footstepClips[index]);
    }
    private void Update()
    {
        if (_seatingTransforms == null || _seatingTransforms.Length == 0) return;
        if (_companionAgent.pathPending) return;

        float speed = _companionAgent.velocity.magnitude;
        _animator.SetFloat("Speed", speed);

        if (!isWaiting)
        {
            if (_companionAgent.remainingDistance <= arrivalDistance)
            {
                if (!_companionAgent.hasPath || _companionAgent.velocity.sqrMagnitude < 0.01f)
                {
                    hasArrived = true;
                    StartCoroutine(WaitAndGoToNextSeat());
                }
            }
        }
        if (hasArrived)
        {
            LookAtTarget(_seatingTransforms[currentIndex]);
        }
    }

    private void MoveToSeatingPosition()
    {
        if (_seatingTransforms == null || _seatingTransforms.Length == 0) return;

        hasArrived = false;
        Transform targetSeat = _seatingTransforms[currentIndex];
        _companionAgent.SetDestination(targetSeat.position);
    }

    private IEnumerator WaitAndGoToNextSeat()
    {
        isWaiting = true;
        _companionAgent.isStopped = true;

        yield return new WaitForSeconds(waitTime);

        currentIndex++;

        if (currentIndex >= _seatingTransforms.Length)
        {
            currentIndex = 0;
        }

        _companionAgent.isStopped = false;
        isWaiting = false;

        MoveToSeatingPosition();
    }

    private void LookAtTarget(Transform target)
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );
    }
}