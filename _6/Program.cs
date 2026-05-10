public interface IState
{
    void Enter();
    void Update();
    void Exit();
}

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
// Стан 1: Очікування
public class IdleState : IState
{
    private SmartBot _bot;
    public IdleState(SmartBot bot) => _bot = bot;

    public void Enter() => Console.WriteLine("Зупинився. Патрулює.");

    public void Update()
    {
        if (_bot.SeesPlayer)
            _bot.SetState(new AttackState(_bot));
    }

    public void Exit() => Console.WriteLine("Виходить з режиму патрулювання.");
}

// Стан 2: Стан Атака
public class AttackState : IState
{
    private SmartBot _bot;
    public AttackState(SmartBot bot) => _bot = bot;

    public void Enter() => Console.WriteLine("Дістав зброю!");

    public void Update()
    {
        Console.WriteLine("Стріляє!");
        if (!_bot.SeesPlayer)
            _bot.SetState(new IdleState(_bot));
    }

    public void Exit() => Console.WriteLine("Сховав зброю.");
}