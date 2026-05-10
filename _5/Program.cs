// 1. Спільний контракт для всіх станів
public interface IState
{
    void Enter();
    void Update();
    void Exit();
}

// 2. Контекст, який керує станами
public class SmartBot
{
    private IState _currentState;
    public bool SeesPlayer { get; set; }

    public void SetState(IState newState)
    {
        _currentState?.Exit();
        _currentState = newState;
        _currentState.Enter();
    }

    public void Update() => _currentState?.Update();
}