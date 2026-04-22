public class PlayerIdleState : IState
{
    private PlayerCharacter _player;

    public PlayerIdleState(PlayerCharacter player)
    {
        _player = player;
    }

    public void Enter() { }

    public void Update()
    {
      
    }

    public void Exit() { }
}