using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class CompanionBehaviour : MonoBehaviour
{
    public enum CompanionState
    {
        Patrol,
        Waiting,
        GoingToPlayer,
        HelpingPlayer
    }

    [Header("References")]
    [SerializeField] private NavMeshAgent _companionAgent;
    [SerializeField] private MockQuizPlayer[] _players;
    [SerializeField] private Animator _animator;
    [SerializeField] private AudioSource _footstepAudio;
    [SerializeField] private AudioClip[] _footstepClips;
    [SerializeField] private CompanionLocalBridgeClient _bridgeClient;
    [SerializeField] private CompanionVoicePlayer _voicePlayer;

    [Header("Patrol")]
    [SerializeField] private float patrolRadius = 10f;
    [SerializeField] private float patrolWaitTime = 2.5f;
    [SerializeField] private float arrivalDistance = 0.8f;
    [SerializeField] private int patrolPointAttempts = 12;

    [Header("Help")]
    [SerializeField] private float helpDuration = 4f;
    [SerializeField] private float helpCooldownPerPlayer = 12f;
    [SerializeField] private int minimumScoreGapToHelp = 2;

    [Header("Look")]
    [SerializeField] private float rotateSpeed = 6f;

    [Header("Brain")]
    [SerializeField] private float decisionInterval = 5f;
    [SerializeField] private bool useLLMDecisions = true;

    private const float VELOCITY_THRESHOLD = 0.01f;
    private const float DIRECTION_THRESHOLD = 0.001f;
    private const float GIZMO_SPHERE_SIZE = 0.2f;

    [Header("Personality")]
    [TextArea(2, 5)]
    [SerializeField]
    private string _companionPersona =
        "A witty, playful, lightly sarcastic quiz companion who teases players but is always helpful.";
    [SerializeField] private string defaultMood = "playful";

    [Header("Mock Debug")]
    [SerializeField] private MockQuizPlayer debugFocusPlayer;
    [SerializeField] private bool clearFlagsAfterReaction = true;

    [Header("Debug")]
    [SerializeField] private bool debugStateChanges = true;
    [SerializeField] private bool debugDecisions = true;
    [SerializeField] private bool debugDestinations = true;

    private CompanionState _currentState = CompanionState.Patrol;
    private float _nextDecisionTime = 0f;
    private bool _isRequestingDecision = false;

    private Vector3 _currentPatrolTarget;
    private MockQuizPlayer _currentPlayerTarget;
    private Coroutine _stateCoroutine;

    public CompanionState CurrentState
    {
        get { return _currentState; }
    }

    private void Start()
    {
        if (_companionAgent == null)
            _companionAgent = GetComponent<NavMeshAgent>();

        if (_animator == null)
            _animator = GetComponent<Animator>();

        if (_bridgeClient == null)
            _bridgeClient = GetComponent<CompanionLocalBridgeClient>();

        if (_voicePlayer == null)
            _voicePlayer = GetComponent<CompanionVoicePlayer>();

        if (_companionAgent == null)
        {
            Debug.LogError("CompanionBehaviour: geen NavMeshAgent gevonden.");
            enabled = false;
            return;
        }

        _companionAgent.stoppingDistance = arrivalDistance;
        _companionAgent.updateRotation = true;

        ChangeState(CompanionState.Patrol);
        SetRandomPatrolDestination();
    }

    private void Update()
    {
        UpdateAnimation();

        if (_companionAgent.pathPending)
            return;

        switch (_currentState)
        {
            case CompanionState.Patrol:
                HandlePatrolState();
                break;

            case CompanionState.Waiting:
                HandleWaitingState();
                break;

            case CompanionState.GoingToPlayer:
                HandleGoingToPlayerState();
                break;

            case CompanionState.HelpingPlayer:
                HandleHelpingPlayerState();
                break;
        }

        LookAtPlayerIfIdle();

        if (useLLMDecisions && !_isRequestingDecision && Time.time >= _nextDecisionTime)
        {
            _nextDecisionTime = Time.time + decisionInterval;
            StartCoroutine(RequestBrainDecision("tick"));
        }
    }

    private void HandlePatrolState()
    {
        if (HasReachedDestination())
        {
            StartStateCoroutine(WaitAndContinuePatrol());
        }
    }

    private void HandleWaitingState()
    {
        // Idle rotation handled in LookAtPlayerIfIdle()
    }

    private void HandleGoingToPlayerState()
    {
        if (_currentPlayerTarget == null)
        {
            ReturnToPatrol();
            return;
        }

        _companionAgent.SetDestination(_currentPlayerTarget.transform.position);

        if (HasReachedDestination())
        {
            StartStateCoroutine(HelpPlayerCoroutine());
        }
    }

    private void HandleHelpingPlayerState()
    {
        if (_currentPlayerTarget != null)
        {
            LookAtTarget(_currentPlayerTarget.transform);
        }
    }

    private void UpdateAnimation()
    {
        if (_animator == null)
            return;

        float speed = _companionAgent.velocity.magnitude;
        _animator.SetFloat("Speed", speed);
    }

    private bool HasReachedDestination()
    {
        if (_companionAgent.pathPending)
            return false;

        if (_companionAgent.remainingDistance > arrivalDistance)
            return false;

        return !_companionAgent.hasPath || _companionAgent.velocity.sqrMagnitude < VELOCITY_THRESHOLD;
    }

    private void SetRandomPatrolDestination()
    {
        Vector3 randomPoint;
        if (!TryGetRandomNavMeshPoint(transform.position, patrolRadius, out randomPoint))
        {
            Debug.LogWarning("[Companion] Kon geen patrol punt op NavMesh vinden.");
            return;
        }

        _currentPatrolTarget = randomPoint;
        _currentPlayerTarget = null;

        ChangeState(CompanionState.Patrol);
        _companionAgent.isStopped = false;
        _companionAgent.SetDestination(_currentPatrolTarget);

        if (debugDestinations)
        {
            Debug.Log($"[Companion] Patrol bestemming: {_currentPatrolTarget}");
        }
    }

    private bool TryGetRandomNavMeshPoint(Vector3 center, float radius, out Vector3 result)
    {
        for (int i = 0; i < patrolPointAttempts; i++)
        {
            Vector3 randomDirection = Random.insideUnitSphere * radius;
            randomDirection += center;
            randomDirection.y = center.y;

            if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, radius, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

        result = center;
        return false;
    }

    private IEnumerator WaitAndContinuePatrol()
    {
        ChangeState(CompanionState.Waiting);
        _companionAgent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime);

        _companionAgent.isStopped = false;
        SetRandomPatrolDestination();
    }

    private void SetPlayerTarget(MockQuizPlayer player)
    {
        if (player == null)
            return;

        _currentPlayerTarget = player;
        ChangeState(CompanionState.GoingToPlayer);

        _companionAgent.isStopped = false;
        _companionAgent.SetDestination(player.transform.position);

        if (debugDestinations)
        {
            Debug.Log($"[Companion] Gaat naar speler: {player.playerName} | score: {player.score}");
        }
    }

    private IEnumerator HelpPlayerCoroutine()
    {
        ChangeState(CompanionState.HelpingPlayer);
        _companionAgent.isStopped = true;

        if (_currentPlayerTarget != null)
        {
            _currentPlayerTarget.lastHelpTime = Time.time;

            Debug.Log($"[Companion] Helpt speler: {_currentPlayerTarget.playerName}");

            // tijdelijke mock hulp
            _currentPlayerTarget.score += 1;

            // Engels gehouden zodat je geen vaste Nederlandse zin meer krijgt.
            if (_voicePlayer != null)
            {
                _voicePlayer.Speak($"{_currentPlayerTarget.playerName}, try not to implode. I've got you.");
            }
        }

        yield return new WaitForSeconds(helpDuration);
        ReturnToPatrol();
    }

    private void ReturnToPatrol()
    {
        _companionAgent.isStopped = false;
        _currentPlayerTarget = null;
        SetRandomPatrolDestination();
    }

    private IEnumerator RequestBrainDecision(string trigger)
    {
        if (_bridgeClient == null)
            yield break;

        _isRequestingDecision = true;

        BrainContextRequest context = BuildContext(trigger);

        yield return _bridgeClient.RequestDecision(
            context,
            OnBrainDecisionReceived,
            error => Debug.LogError("[Companion] Brain error: " + error)
        );

        _isRequestingDecision = false;
    }

    private BrainContextRequest BuildContext(string trigger)
    {
        var validPlayers = _players.Where(p => p != null).ToArray();

        int lowestScore = validPlayers.Length > 0 ? validPlayers.Min(p => p.score) : 0;
        int highestScore = validPlayers.Length > 0 ? validPlayers.Max(p => p.score) : 0;

        BrainPlayerInfo[] infos = validPlayers
            .Select(p => new BrainPlayerInfo
            {
                playerName = p.playerName,
                score = p.score,
                distance = Vector3.Distance(transform.position, p.transform.position),
                canBeHelped = (Time.time - p.lastHelpTime >= helpCooldownPerPlayer) &&
                              ((highestScore - p.score) >= minimumScoreGapToHelp),
                isLowestScore = p.score == lowestScore,
                isHighestScore = p.score == highestScore,
                justAnsweredCorrect = p.justAnsweredCorrect,
                justAnsweredWrong = p.justAnsweredWrong,
                needsEncouragement = p.needsEncouragement,
                secondsSinceLastInteraction = Time.time - p.lastInteractionTime
            })
            .ToArray();

        return new BrainContextRequest
        {
            currentState = _currentState.ToString(),
            isMoving = _companionAgent.velocity.sqrMagnitude > 0.01f,
            currentTargetPlayerName = _currentPlayerTarget != null ? _currentPlayerTarget.playerName : "",
            trigger = trigger,
            companionPersona = _companionPersona,
            mood = defaultMood,
            currentFocusPlayerName = debugFocusPlayer != null ? debugFocusPlayer.playerName : "",
            players = infos
        };
    }

    private void OnBrainDecisionReceived(CompanionDecision decision)
    {
        if (decision == null)
            return;

        if (debugDecisions)
        {
            Debug.Log($"[Companion] Decision: {decision.intent} | target={decision.targetPlayerName} | speak={decision.speakNow} | reason={decision.reason}");
        }

        MockQuizPlayer spokenTarget = FindPlayerByName(decision.targetPlayerName);

        if (decision.speakNow && !string.IsNullOrWhiteSpace(decision.utterance) && _voicePlayer != null)
        {
            _voicePlayer.Speak(decision.utterance);

            if (spokenTarget != null)
            {
                MarkPlayerInteraction(spokenTarget);
            }
        }

        switch (decision.intent)
        {
            case "help_player":
                {
                    MockQuizPlayer target = FindPlayerByName(decision.targetPlayerName);
                    if (target != null && CanHelpPlayer(target))
                    {
                        MarkPlayerInteraction(target);
                        SetPlayerTarget(target);
                    }
                    break;
                }

            case "encourage_player":
                {
                    MockQuizPlayer target = FindPlayerByName(decision.targetPlayerName);
                    if (target != null)
                    {
                        MarkPlayerInteraction(target);
                    }
                    break;
                }

            case "joke":
                {
                    // Alleen praten, geen extra actie nodig.
                    break;
                }

            case "wait":
                {
                    // Niets doen.
                    break;
                }

            case "patrol":
            default:
                {
                    if (_currentState == CompanionState.Waiting)
                    {
                        _companionAgent.isStopped = false;
                        SetRandomPatrolDestination();
                    }
                    break;
                }
        }

        if (clearFlagsAfterReaction)
        {
            ClearPlayerFlags();
        }
    }

    private MockQuizPlayer FindPlayerByName(string playerName)
    {
        if (string.IsNullOrWhiteSpace(playerName) || _players == null)
            return null;

        return _players.FirstOrDefault(p => p != null && p.playerName == playerName);
    }

    private bool CanHelpPlayer(MockQuizPlayer player)
    {
        if (player == null || _players == null || _players.Length == 0)
            return false;

        int highestScore = _players.Where(p => p != null).Max(p => p.score);
        bool cooldownOk = Time.time - player.lastHelpTime >= helpCooldownPerPlayer;
        bool scoreGapOk = (highestScore - player.score) >= minimumScoreGapToHelp;

        // alleen hulp als er echt een achterstand is
        return cooldownOk && scoreGapOk;
    }

    private MockQuizPlayer GetLookTargetPlayer()
    {
        if (_players == null || _players.Length == 0)
            return null;

        if (_currentPlayerTarget != null)
            return _currentPlayerTarget;

        if (debugFocusPlayer != null)
            return debugFocusPlayer;

        return _players
            .Where(p => p != null)
            .OrderBy(p => Vector3.Distance(transform.position, p.transform.position))
            .FirstOrDefault();
    }

    private bool IsStandingStill()
    {
        return !_companionAgent.pathPending &&
               _companionAgent.velocity.sqrMagnitude < VELOCITY_THRESHOLD;
    }

    private void LookAtPlayerIfIdle()
    {
        if (!IsStandingStill())
            return;

        MockQuizPlayer player = GetLookTargetPlayer();
        if (player != null)
        {
            LookAtTarget(player.transform);
        }
    }

    private void LookAtTarget(Transform target)
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < DIRECTION_THRESHOLD)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );
    }

    private void ChangeState(CompanionState newState)
    {
        if (_currentState == newState)
            return;

        _currentState = newState;

        if (debugStateChanges)
        {
            Debug.Log($"[Companion] State changed to: {_currentState}");
        }
    }

    private void StartStateCoroutine(IEnumerator routine)
    {
        if (_stateCoroutine != null)
        {
            StopCoroutine(_stateCoroutine);
        }

        _stateCoroutine = StartCoroutine(routine);
    }

    private void ClearPlayerFlags()
    {
        if (_players == null)
            return;

        foreach (var p in _players)
        {
            if (p == null)
                continue;

            p.justAnsweredCorrect = false;
            p.justAnsweredWrong = false;
            p.needsEncouragement = false;
        }
    }

    public void OnFootstep()
    {
        if (_footstepAudio == null || _footstepClips == null || _footstepClips.Length == 0)
            return;

        int index = Random.Range(0, _footstepClips.Length);
        _footstepAudio.PlayOneShot(_footstepClips[index]);
    }

    [ContextMenu("Brain/Force Tick")]
    public void ForceTickNow()
    {
        if (Application.isPlaying)
            StartCoroutine(RequestBrainDecision("tick"));
    }

    [ContextMenu("Brain/React To Wrong Answer")]
    public void ReactToWrongAnswer()
    {
        if (Application.isPlaying)
            StartCoroutine(RequestBrainDecision("player_answered_wrong"));
    }

    [ContextMenu("Brain/React To Correct Answer")]
    public void ReactToCorrectAnswer()
    {
        if (Application.isPlaying)
            StartCoroutine(RequestBrainDecision("player_answered_correct"));
    }

    [ContextMenu("Brain/Tell Joke")]
    public void TellJokeNow()
    {
        if (Application.isPlaying)
            StartCoroutine(RequestBrainDecision("tell_joke"));
    }

    [ContextMenu("Brain/Clear Player Flags")]
    public void ClearAllPlayerFlagsNow()
    {
        ClearPlayerFlags();
    }
    private void MarkPlayerInteraction(MockQuizPlayer player)
    {
        if (player == null)
            return;

        player.lastInteractionTime = Time.time;
        debugFocusPlayer = player;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, patrolRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(_currentPatrolTarget, GIZMO_SPHERE_SIZE);

        if (_currentPlayerTarget != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, _currentPlayerTarget.transform.position);
        }
    }
}