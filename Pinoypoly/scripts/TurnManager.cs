using Godot;
using System;
using System.Collections.Generic;

public partial class TurnManager : Node
{
	private PhysicsDice _dice;
	private RichTextLabel _logBox;
	private List<PlayerToken> _activeTokens = new();
	private List<RichTextLabel> _playerLabels = new();
	private int _turnIndex = 0;

	// Buy Modal UI
	private Control _buyModal;
	private Label _buyDetails;
	private Button _buyBtn;
	private Button _passBtn;
	private TileInfo _pendingTile;
	private PlayerData _pendingPlayer;

	public override void _Ready()
	{
		GameSettings.ResetGame();

		_dice = GetNode<PhysicsDice>("../PhysicsDice");
		_logBox = GetNodeOrNull<RichTextLabel>("../AuditLog/LogBox");

		_dice.DiceRolled += OnDiceRolled;

		// Modal Bindings
		_buyModal = GetNodeOrNull<Control>("../BuyModal");
		if (_buyModal != null)
		{
			_buyDetails = _buyModal.GetNode<Label>("VBoxContainer/DetailsLabel");
			_buyBtn = _buyModal.GetNode<Button>("VBoxContainer/Buttons/BuyBtn");
			_passBtn = _buyModal.GetNode<Button>("VBoxContainer/Buttons/PassBtn");

			_buyBtn.Pressed += OnBuyConfirmed;
			_passBtn.Pressed += OnPassConfirmed;
			_buyModal.Visible = false;
		}

		// Collect Player Tokens
		_activeTokens.Clear();
		for (int i = 0; i < 4; i++)
		{
			var token = GetNodeOrNull<PlayerToken>($"../PlayerToken{i}");
			if (token != null)
			{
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
		}

		// Collect SALN Labels
		_playerLabels.Clear();
		for (int i = 0; i < 4; i++)
		{
			var label = GetNodeOrNull<RichTextLabel>($"../PlayerPanel/P{i}Label");
			if (label != null)
			{
				if (i < GameSettings.ActivePlayers.Count)
				{
					_playerLabels.Add(label);
				}
				else
				{
					label.Visible = false;
				}
			}
		}

		UpdateAllSalnCards();

		Log("[b][color=yellow]=== PINOY POLY STARTED ===[/color][/b]");
		Log($"Active Players: {GameSettings.ActivePlayers.Count}");

		StartTurn();
	}

	private void Log(string message)
	{
		if (_logBox == null) return;
		_logBox.AppendText(message + "\n");
	}

	private void UpdateAllSalnCards()
	{
		for (int i = 0; i < GameSettings.ActivePlayers.Count; i++)
		{
			if (i < _playerLabels.Count)
			{
				var player = GameSettings.ActivePlayers[i];
				UpdatePlayerCard(i, player.Money, player.OwnedTiles.Count);
			}
		}
	}

	private void UpdatePlayerCard(int playerIndex, int cash, int propCount)
	{
		if (playerIndex >= _playerLabels.Count) return;

		string[] playerColors = { "#1a1a1a", "#990000", "#006688", "#886600" };
		string color = playerColors[playerIndex % playerColors.Length];
		var pData = GameSettings.ActivePlayers[playerIndex];
		string type = pData.IsAi ? "AI" : "You";

		_playerLabels[playerIndex].Text =
			$"[b][color={color}]P{playerIndex + 1}[/color][/b] ({type})\n" +
			$"Cash: [b]P{cash:N0}[/b]\n" +
			$"Props: [b]{propCount}[/b]";
	}

	private void StartTurn()
	{
		var player = GameSettings.ActivePlayers[_turnIndex];
		Log($"\n[color=cyan]-- P{player.Id + 1}'s Turn ({(player.IsAi ? "AI" : "Human")}) --[/color]");

		if (player.IsAi)
		{
			_dice.CanRoll = false;
			GetTree().CreateTimer(1.0f).Timeout += () => _dice.AiRoll();
		}
		else
		{
			_dice.CanRoll = true;
			Log("[color=black]Your turn! Fling dice or press Space.[/color]");
		}
	}

	private void OnDiceRolled(int value)
	{
		var player = GameSettings.ActivePlayers[_turnIndex];
		Log($"P{player.Id + 1} rolled a [b]{value}[/b]!");

		var token = _activeTokens[_turnIndex];
		int oldIndex = token.CurrentTileIndex;

		if (oldIndex + value >= 40)
		{
			player.Money += 200;
			Log($"[color=green]P{player.Id + 1} passed START! +P200 Allowance (Total: P{player.Money:N0})[/color]");
			UpdateAllSalnCards();
		}

		token.MoveSteps(value);
	}

	private void OnPlayerMoveFinished()
	{
		var player = GameSettings.ActivePlayers[_turnIndex];
		var token = _activeTokens[_turnIndex];
		int tileIndex = token.CurrentTileIndex;
		TileInfo tile = BoardData.Tiles[tileIndex];

		Log($"Landed on: [b]{tile.Name}[/b]");

		ResolveTileLanding(player, tile);
	}

	private void ResolveTileLanding(PlayerData player, TileInfo tile)
	{
		switch (tile.Type)
		{
			case TileType.Property:
				if (tile.OwnerId == -1)
				{
					// If AI: auto-decide
					if (player.IsAi)
					{
						if (player.Money >= tile.Price)
						{
							BuyProperty(player, tile);
						}
						else
						{
							Log($"P{player.Id + 1} cannot afford {tile.Name}.");
						}
						EndTurn();
					}
					else
					{
						// Human Player: prompt to buy if affordable
						if (player.Money >= tile.Price && _buyModal != null)
						{
							_pendingPlayer = player;
							_pendingTile = tile;
							_buyDetails.Text = $"{tile.Name}\nPrice: P{tile.Price:N0} | Rent: P{tile.Rent:N0}";
							_buyModal.Visible = true;
							// Wait for button press - do NOT end turn yet!
							return;
						}
						else
						{
							Log($"You cannot afford {tile.Name} (P{tile.Price:N0}).");
							EndTurn();
						}
					}
					return;
				}
				else if (tile.OwnerId != player.Id)
				{
					var owner = GameSettings.ActivePlayers.Find(p => p.Id == tile.OwnerId);
					if (owner != null)
					{
						int rent = tile.Rent;
						player.Money -= rent;
						owner.Money += rent;
						Log($"[color=red]P{player.Id + 1} paid P{rent:N0} rent to P{owner.Id + 1}![/color]");
					}
				}
				else
				{
					Log($"P{player.Id + 1} visits their own property.");
				}
				break;

			case TileType.Tax:
				player.Money -= tile.Price;
				Log($"[color=red]P{player.Id + 1} paid P{tile.Price:N0} in taxes![/color]");
				break;

			case TileType.GoToJail:
				Log($"[color=red]Huli Ka! P{player.Id + 1} goes to Jail![/color]");
				_activeTokens[_turnIndex].TeleportTo(10);
				break;

			case TileType.Special:
				Log("Special tile: (Card event coming soon)");
				break;

			case TileType.FreeParking:
				Log("Tambay mode. Free parking!");
				break;

			default:
				break;
		}

		EndTurn();
	}

	private void BuyProperty(PlayerData player, TileInfo tile)
	{
		player.Money -= tile.Price;
		tile.OwnerId = player.Id;
		player.OwnedTiles.Add(tile.Index);
		Log($"[color=yellow]P{player.Id + 1} BOUGHT {tile.Name} for P{tile.Price:N0}![/color]");
	}

	private void OnBuyConfirmed()
	{
		if (_pendingPlayer == null || _pendingTile == null) return;
		_buyModal.Visible = false;
		BuyProperty(_pendingPlayer, _pendingTile);
		_pendingPlayer = null;
		_pendingTile = null;
		EndTurn();
	}

	private void OnPassConfirmed()
	{
		if (_pendingPlayer == null || _pendingTile == null) return;
		_buyModal.Visible = false;
		Log($"P{_pendingPlayer.Id + 1} passed on {_pendingTile.Name}.");
		_pendingPlayer = null;
		_pendingTile = null;
		EndTurn();
	}

	private void EndTurn()
	{
		UpdateAllSalnCards();

		GetTree().CreateTimer(1.0f).Timeout += () =>
		{
			_turnIndex = (_turnIndex + 1) % GameSettings.ActivePlayers.Count;
			StartTurn();
		};
	}
}
