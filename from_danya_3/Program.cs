using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("-_-_- Завдання 3: Банківський рахунок -_-_-");

var model = FsmModel.LoadFromOutput("bankAccount.json");
var bank = new BankAccount(model);

bank.Send("Withdraw");
bank.Send("Block");
bank.Send("Withdraw");
bank.Send("Close");
bank.Send("Unblock");

public class BankAccount
{
    public string CurrentState { get; private set; }
    private readonly string _unknownPolicy;
    private readonly Dictionary<(string, string), string> _transitions = new();

    public BankAccount(FsmModel model)
    {
        CurrentState = model.InitialState;
        _unknownPolicy = model.UnknownPolicy;

        foreach (var t in model.Transitions)
            _transitions[(t.From, t.Event)] = t.To;
    }

    public void Send(string fsmEvent)
    {
        if (CurrentState == "Closed")
        {
            Console.WriteLine($"[{_unknownPolicy}] Рахунок закрито. Будь-які дії відхилено.");
            return;
        }

        if (_transitions.TryGetValue((CurrentState, fsmEvent), out string? nextState))
        {
            CurrentState = nextState;
            Console.WriteLine($"[BankAccount] Виконано {fsmEvent}. Стан: {CurrentState}");
        }
        else
        {
            Console.WriteLine($"[{_unknownPolicy}] Недопустима дія '{fsmEvent}' для стану '{CurrentState}'");
        }
    }
}

public sealed class FsmModel
{
    public string Name { get; init; } = string.Empty;
    public string Version { get; init; } = "1.0.0";
    public string InitialState { get; init; } = string.Empty;
    public string UnknownPolicy { get; init; } = "error";
    public List<string> States { get; init; } = new();
    public List<string> Events { get; init; } = new();
    public List<Transition> Transitions { get; init; } = new();

    public static FsmModel LoadFromOutput(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, fileName);
        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<FsmModel>(json, options)
            ?? throw new InvalidOperationException("Cannot parse model.");
    }
}

public sealed class Transition
{
    public string From { get; init; } = string.Empty;
    public string Event { get; init; } = string.Empty;
    public string To { get; init; } = string.Empty;
}