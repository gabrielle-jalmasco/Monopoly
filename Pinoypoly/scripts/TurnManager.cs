using Godot;
using System.Collections.Generic;

public partial class TurnManager : Node
{
	private PhysicsDice _dice;
	private RichTextLabel _logBox;
	private readonly List<PlayerToken> _activeTokens = new();
	private readonly List<RichTextLabel> _playerLabels = new();
	private int _turnIndex = 0;

	public override void _Ready()
	{
		_dice = GetParent().GetNode<PhysicsDice>("PhysicsDice");
		_logBox = GetParent().GetNode<RichTextLabel>("AuditLog/LogBox");
		_dice.DiceRolled += OnDiceRolled;

		// Setup tokens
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
				token.QueueFree();
			}
		}

		// Setup player dashboard cards
		for (int i = 0; i < 4; i++)
		{
			var label = GetParent().GetNode<RichTextLabel>($"PlayerPanel/P{i}Label");
			if (i < GameSettings.ActivePlayers.Count)
			{
				_playerLabels.Add(label);
				UpdatePlayerCard(i, 1500, 0);
			}
			else
			{
				label.Visible = false; // Hide unused player slots
			}
		}

		Log("[b]--- GAME STARTED ---[/b]");
		StartTurn();
	}

	public void Log(string message)
	{
		if (_logBox != null)
			_logBox.AppendText($"{message}\n");
	}

	public void UpdatePlayerCard(int playerIndex, int cash, int propertyCount)
	{
		var player = GameSettings.ActivePlayers[playerIndex];
		string[] colors = { "white", "#ff5555", "#55ffff", "#ffff55" };
		string role = player.IsAi ? "AI" : "Human";

		_playerLabels[playerIndex].Text = 
			$"[b][color={colors[playerIndex]}]Player {player.Id + 1}[/color][/b] ({role})\n" +
			$"Cash: ₱{cash:N0}\n" +
			$"Props: {propertyCount}";
	}

	private async void StartTurn()
	{
		var player = GameSettings.ActivePlayers[_turnIndex];
		Log($"\n[b]Player {player.Id + 1}'s Turn[/b] {(player.IsAi ? "(AI)" : "")}");

		if (player.IsAi)
		{
			_dice.CanRoll = false;
			await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
			_dice.AiRoll();
		}
		else
		{
			_dice.CanRoll = true;
		}
	}

	private void OnDiceRolled(int value)
	{
		Log($"  > Rolled: [b]{value}[/b]");
		_activeTokens[_turnIndex].MoveSteps(value);
	}

	private async void OnPlayerMoveFinished()
	{
		int tile = _activeTokens[_turnIndex].CurrentTileIndex;
		Log($"  > Landed on Tile {tile}");

		await ToSignal(GetTree().CreateTimer(0.5f), SceneTreeTimer.SignalName.Timeout);

		_turnIndex = (_turnIndex + 1) % _activeTokens.Count;
		StartTurn();
	}
}
