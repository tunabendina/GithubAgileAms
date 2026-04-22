using UnityEngine;

public class PlayerMovingState : IState
{
    private PlayerCharacter _player;
    private Vector3 _target;

    public PlayerMovingState(PlayerCharacter player, Vector3 target)
    {
        _player = player;
        _target = target;
    }

    public void Enter()
    {
        _player.TargetPosition = _target;
    }

    public void Update()
    {
        _player.transform.position = Vector3.MoveTowards(
            _player.transform.position,
            _target,
            _player.MoveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(_player.transform.position, _target) < _player.Threshold)
        {
            _player.SetState(new PlayerIdleState(_player));
        }
    }

    public void Exit() { }
}