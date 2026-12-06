using Godot;
using System.Collections.Generic;

public partial class TurnManager : Node
{
    private PhysicsDice _dice;
    private readonly List<PlayerToken> _activeTokens = new();
    private int _turnIndex = 0;

    public override void _Ready()
    {
        _dice = GetParent().GetNode<PhysicsDice>("PhysicsDice");
        _dice.DiceRolled += OnDiceRolled;

        // Setup active tokens based on Lobby selection
        for (int i = 0; i < 4; i++)
        {
            var token = GetParent().GetNode<PlayerToken>($"PlayerToken{i}");
            if (i < GameSettings.ActivePlayers.Count)
            {
                _activeTokens.Add(token);
                token.MoveFinished += OnPlayerMoveFinished;
            }
            else
            {
                token.QueueFree(); // Remove unused tokens
            }
        }

        StartTurn();
    }

    private async void StartTurn()
    {
        var player = GameSettings.ActivePlayers[_turnIndex];
        GD.Print($"--- Player {player.Id + 1}'s Turn (AI: {player.IsAi}) ---");

        if (player.IsAi)
        {
            _dice.CanRoll = false; // Lock out human mouse input
            await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
            _dice.AiRoll();
        }
        else
        {
            _dice.CanRoll = true; // Human turn: enable mouse / spacebar
        }
    }

    private void OnDiceRolled(int value)
    {
        _activeTokens[_turnIndex].MoveSteps(value);
    }

    private async void OnPlayerMoveFinished()
    {
        await ToSignal(GetTree().CreateTimer(0.5f), SceneTreeTimer.SignalName.Timeout);

        // Next player turn
        _turnIndex = (_turnIndex + 1) % _activeTokens.Count;
        StartTurn();
    }
}