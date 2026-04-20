using UnityEngine;

public class MoveCommand : ICommand
{
    private PlayerCharacter _character;
    private Vector3 _targetPosition;

    public MoveCommand(PlayerCharacter character, Vector3 targetPosition)
    {
        _character = character;
        _targetPosition = targetPosition;
    }

    public void Execute()
    {
        if (_character != null)
        {
            _character.MoveTo(_targetPosition);
            Debug.Log($"Moving to {_targetPosition}");
        }
    }
}