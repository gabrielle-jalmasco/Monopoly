using Godot;
using System;
using System.Collections.Generic;

public partial class TurnManager : Node
{
	private const int JAIL_BAIL = 50;
	private int _jailTarget = 6;
	private RandomNumberGenerator _rng = new RandomNumberGenerator();
	private const int MAX_JAIL_TURNS = 3;

	private PhysicsDice _dice;
	private RichTextLabel _logBox;
	private RichTextLabel _kabanText;
	private List<PlayerToken> _activeTokens = new();
	private List<RichTextLabel> _playerLabels = new();
	private int _turnIndex = 0;
	private int _lastDiceRoll = 1;
	private bool _awaitingJailRoll = false;

	private Button _chanceDeckBtn;
	private Button _chestDeckBtn;
	private bool _awaitingChanceClick = false;
	private bool _awaitingChestClick = false;

	private Control _buyModal;
	private Label _buyDetails;
	private Button _buyBtn;
	private Button _passBtn;
	private TileInfo _pendingTile;
	private PlayerData _pendingPlayer;

	private Control _cardModal;
	private TextureRect _cardImage;
	private Label _cardTitle;
	private Label _cardDesc;
	private Button _cardOkBtn;
	private bool _isInspecting = false;

	private Control _jailModal;
	private Label _jailDetails;
	private Button _jailPayBtn;
	private Button _jailRollBtn;

	public override void _Ready()
	{
		GameSettings.ResetGame();
		_rng.Randomize();
		_dice = GetNode<PhysicsDice>("../PhysicsDice");
		_logBox = GetNodeOrNull<RichTextLabel>("../AuditLog/LogBox");
		_kabanText = GetNodeOrNull<RichTextLabel>("../AuditLog/KabanText");
		_dice.DiceRolled += OnDiceRolled;

		if (_logBox != null)
		{
			_logBox.MetaClicked += OnLogMetaClicked;
			_logBox.MetaUnderlined = false;
			_logBox.MouseFilter = Control.MouseFilterEnum.Stop;
		}

		_chanceDeckBtn = GetNodeOrNull<Button>("../ChanceDeckBtn");
		_chestDeckBtn = GetNodeOrNull<Button>("../ChestDeckBtn");
		if (_chanceDeckBtn != null) _chanceDeckBtn.Pressed += OnChanceDeckPressed;
		if (_chestDeckBtn != null) _chestDeckBtn.Pressed += OnChestDeckPressed;

		_buyModal = GetNodeOrNull<Control>("../BuyModal");
		if (_buyModal != null)
		{
			_buyModal.ZIndex = 25;
			_buyDetails = _buyModal.GetNode<Label>("VBoxContainer/DetailsLabel");
			_buyBtn = _buyModal.GetNode<Button>("VBoxContainer/Buttons/BuyBtn");
			_passBtn = _buyModal.GetNode<Button>("VBoxContainer/Buttons/PassBtn");
			_buyBtn.Pressed += OnBuyConfirmed;
			_passBtn.Pressed += OnPassConfirmed;
			_buyModal.Visible = false;
		}

		_cardModal = GetNodeOrNull<Control>("../CardModal");
		if (_cardModal != null)
		{
			_cardModal.ZIndex = 25;
			_cardTitle = _cardModal.GetNodeOrNull<Label>("VBoxContainer/CardTitle");
			_cardDesc = _cardModal.GetNodeOrNull<Label>("VBoxContainer/CardDesc");
			_cardImage = _cardModal.GetNodeOrNull<TextureRect>("VBoxContainer/CardImage");
			_cardOkBtn = _cardModal.GetNodeOrNull<Button>("VBoxContainer/Buttons/CardOkBtn")
					  ?? _cardModal.GetNodeOrNull<Button>("VBoxContainer/Buttons/Card0kBtn")
					  ?? _cardModal.GetNodeOrNull<Button>("VBoxContainer/CardOkBtn");
			if (_cardOkBtn != null) _cardOkBtn.Pressed += OnCardDismissed;
			_cardModal.Visible = false;
		}

		_jailModal = GetNodeOrNull<Control>("../JailModal");
		if (_jailModal != null)
		{
			_jailModal.ZIndex = 25;
			_jailDetails = _jailModal.GetNode<Label>("VBoxContainer/DetailsLabel");
			_jailPayBtn = _jailModal.GetNode<Button>("VBoxContainer/Buttons/JailPayBtn");
			_jailRollBtn = _jailModal.GetNode<Button>("VBoxContainer/Buttons/JailRollBtn");
			_jailPayBtn.Pressed += OnJailPayPressed;
			_jailRollBtn.Pressed += OnJailRollPressed;
			_jailModal.Visible = false;
		}

		_activeTokens.Clear();
		for (int i = 0; i < 4; i++)
		{
			var token = GetNodeOrNull<PlayerToken>($"../PlayerToken{i}");
			if (token != null)
			{
				if (i < GameSettings.ActivePlayers.Count) { _activeTokens.Add(token); token.MoveFinished += OnPlayerMoveFinished; }
				else token.QueueFree();
			}
		}

		_playerLabels.Clear();
		for (int i = 0; i < 4; i++)
		{
			var label = GetNodeOrNull<RichTextLabel>($"../PlayerPanel/P{i}Label");
			if (label != null)
			{
				if (i < GameSettings.ActivePlayers.Count) _playerLabels.Add(label);
				else label.Visible = false;
			}
		}

		UpdateAllSalnCards();
		UpdateKabanBadge();
		Log("[b][color=yellow]=== PINOY POLY STARTED ===[/color][/b]");
		StartTurn();
	}

	private void Log(string m) { if (_logBox != null) _logBox.AppendText(m + "\n"); }
	private void UpdateKabanBadge() { if (_kabanText != null) _kabanText.Text = $"[center][b][color=#990000]🏛 KABAN NG BAYAN[/color][/b]\n[b]P{GameSettings.KabanNgBayan:N0}[/b][/center]"; }
	private void UpdateAllSalnCards() { for (int i = 0; i < GameSettings.ActivePlayers.Count; i++) if (i < _playerLabels.Count) UpdatePlayerCard(i, GameSettings.ActivePlayers[i].Money, GameSettings.ActivePlayers[i].OwnedTiles.Count); }

	private void UpdatePlayerCard(int idx, int cash, int props)
	{
		if (idx >= _playerLabels.Count) return;
		var p = GameSettings.ActivePlayers[idx];
		if (p.IsBankrupt) { _playerLabels[idx].Text = $"[b]P{idx + 1} {(p.IsAi ? "(AI)" : "(You)")}[/b]\n[b][color=red]BANKRUPT[/color][/b]"; return; }
		if (p.IsInJail) { _playerLabels[idx].Text = $"[b]P{idx + 1} {(p.IsAi ? "(AI)" : "(You)")}[/b] [color=red](IN JAIL {p.JailTurns + 1}/3)[/color]\nCash: [b]P{cash:N0}[/b]\nProps: [b]{props}[/b]"; return; }
		string[] c = { "#1a1a1a", "#990000", "#006688", "#886600" };
		_playerLabels[idx].Text = $"[b][color={c[idx % c.Length]}]P{idx + 1}[/color][/b] ({(p.IsAi ? "AI" : "You")})\nCash: [b]P{cash:N0}[/b]\nProps: [b]{props}[/b]";
	}

	private bool CheckBankruptcy(PlayerData p)
	{
		if (p.Money > 0 || p.IsBankrupt) return false;
		p.IsBankrupt = true; p.Money = 0; p.IsInJail = false;
		foreach (int t in new List<int>(p.OwnedTiles)) { BoardData.Tiles[t].OwnerId = -1; BoardData.Tiles[t].HouseCount = 0; }
		p.OwnedTiles.Clear();
		int idx = GameSettings.ActivePlayers.IndexOf(p);
		if (idx >= 0 && idx < _activeTokens.Count) _activeTokens[idx].Modulate = new Color(1, 1, 1, 0.35f);
		Log($"[b][color=red]💸 P{p.Id + 1} is BANKRUPT! Properties to Bank![/color][/b]");
		UpdateAllSalnCards(); return true;
	}

	private void SendToJail(PlayerData p)
	{
		p.IsInJail = true; p.JailTurns = 0;
		_activeTokens[_turnIndex].TeleportTo(10);
		Log($"[color=red]Huli Ka! P{p.Id + 1} to KULUNGAN![/color]");
		UpdateAllSalnCards();
	}

	private void StartTurn()
	{
		int safety = 0; while (GameSettings.ActivePlayers[_turnIndex].IsBankrupt && safety < 10) { _turnIndex = (_turnIndex + 1) % GameSettings.ActivePlayers.Count; safety++; }
		var player = GameSettings.ActivePlayers[_turnIndex];
		if (player.IsBankrupt) { EndTurn(); return; }
		Log($"\n[color=cyan]-- P{player.Id + 1}'s Turn ({(player.IsAi ? "AI" : "Human")}) {(player.IsInJail ? "[JAIL]" : "")} --[/color]");
		UpdateAllSalnCards();
		if (player.IsInJail) { HandleJailTurn(player); return; }
		if (player.IsAi) { _dice.CanRoll = false; GetTree().CreateTimer(1.0f).Timeout += () => _dice.AiRoll(); }
		else { _dice.CanRoll = true; Log("[color=gray]Your turn! Fling dice or press Space.[/color]"); }
	}

	private void HandleJailTurn(PlayerData player)
	{
		_awaitingJailRoll = false;
		_jailTarget = _rng.RandiRange(1, 6);

		if (player.IsAi)
		{
			bool shouldPay = player.JailTurns >= 2 || player.Money > 600;
			if (shouldPay && player.Money >= JAIL_BAIL)
			{
				player.Money -= JAIL_BAIL; GameSettings.KabanNgBayan += JAIL_BAIL; UpdateKabanBadge();
				Log($"[color=yellow]P{player.Id + 1} (AI) paid P{JAIL_BAIL} bail to exit jail![/color]");
				if (CheckBankruptcy(player)) { EndTurn(); return; }
				player.IsInJail = false; player.JailTurns = 0; UpdateAllSalnCards();
				GetTree().CreateTimer(0.8f).Timeout += () => _dice.AiRoll();
			}
			else
			{
				Log($"P{player.Id + 1} (AI) attempts to roll a {_jailTarget} to escape! (Try {player.JailTurns + 1}/3)");
				_awaitingJailRoll = true;
				_dice.CanRoll = false;
				GetTree().CreateTimer(1.0f).Timeout += () => _dice.AiRoll();
			}
		}
		else
		{
			_jailDetails.Text = $"Turn {player.JailTurns + 1}/3 in KULUNGAN\nPay P{JAIL_BAIL} Bail or Roll a {_jailTarget} to escape free!";
			_jailRollBtn.Text = $"ROLL FOR {_jailTarget}!";
			_jailPayBtn.Disabled = player.Money < JAIL_BAIL;
			_jailModal.Visible = true;
			_dice.CanRoll = false;
		}
	}

	private void OnJailPayPressed()
	{
		var player = GameSettings.ActivePlayers[_turnIndex];
		if (player.Money < JAIL_BAIL) return;
		_jailModal.Visible = false;
		player.Money -= JAIL_BAIL; GameSettings.KabanNgBayan += JAIL_BAIL; UpdateKabanBadge();
		Log($"[color=yellow]P{player.Id + 1} paid P{JAIL_BAIL} bail![/color]");
		if (CheckBankruptcy(player)) { EndTurn(); return; }
		player.IsInJail = false; player.JailTurns = 0; UpdateAllSalnCards();
		_dice.CanRoll = true;
		Log("[color=gray]You are free! Fling dice or press Space to move.[/color]");
	}

	private void OnJailRollPressed()
	{
		_jailModal.Visible = false;
		Log($"You attempt to roll a {_jailTarget} to escape!");
		_awaitingJailRoll = true;
		_dice.CanRoll = true;
		Log($"[color=gray]Fling dice or press Space! Need a {_jailTarget}![/color]");
	}

	private void OnDiceRolled(int value)
	{
		_lastDiceRoll = value;
		if (_awaitingJailRoll)
		{
			_awaitingJailRoll = false;
			var player = GameSettings.ActivePlayers[_turnIndex];
			Log($"P{player.Id + 1} rolled a [b]{value}[/b] in jail!");
			if (value == _jailTarget)
			{
				Log($"[color=green]FREEDOM! Rolled {_jailTarget}! P{player.Id + 1} escapes![/color]");
				player.IsInJail = false; player.JailTurns = 0; UpdateAllSalnCards();
				var token = _activeTokens[_turnIndex];
				if (token.CurrentTileIndex + value >= 40) { player.Money += 200; Log($"[color=green]Passed GO! +P200[/color]"); UpdateAllSalnCards(); }
				token.MoveSteps(value);
			}
			else
			{
				player.JailTurns++;
				if (player.JailTurns >= MAX_JAIL_TURNS)
				{
					Log($"[color=red]Failed! Need {_jailTarget}. Stay in jail ({player.JailTurns}/3).[/color]");
					if (player.Money >= JAIL_BAIL)
					{
						player.Money -= JAIL_BAIL; GameSettings.KabanNgBayan += JAIL_BAIL; UpdateKabanBadge();
						if (CheckBankruptcy(player)) { EndTurn(); return; }
						Log($"[color=yellow]Auto-paid bail. Moving {value} steps![/color]");
						player.IsInJail = false; player.JailTurns = 0; UpdateAllSalnCards();
						var token = _activeTokens[_turnIndex];
						if (token.CurrentTileIndex + value >= 40) { player.Money += 200; Log($"[color=green]Passed GO! +P200[/color]"); }
						token.MoveSteps(value);
					}
					else
					{
						Log($"[color=red]Cannot pay bail! Stuck![/color]");
						if (CheckBankruptcy(player)) { }; EndTurn();
					}
				}
				else
				{
					Log($"[color=red]Failed! Need {_jailTarget}. Stay in jail ({player.JailTurns}/3).[/color]");
					UpdateAllSalnCards(); EndTurn();
				}
			}
			return;
		}

		var pl = GameSettings.ActivePlayers[_turnIndex];
		Log($"P{pl.Id + 1} rolled a [b]{value}[/b]!");
		var tk = _activeTokens[_turnIndex];
		if (tk.CurrentTileIndex + value >= 40) { pl.Money += 200; Log($"[color=green]P{pl.Id + 1} passed START! +P200[/color]"); UpdateAllSalnCards(); }
		tk.MoveSteps(value);
	}

	private void OnPlayerMoveFinished()
	{
		var player = GameSettings.ActivePlayers[_turnIndex];
		var token = _activeTokens[_turnIndex];
		TileInfo tile = BoardData.Tiles[token.CurrentTileIndex];
		Log($"Landed on: [b]{tile.Name}[/b]");
		ResolveTileLanding(player, tile);
	}

	private int CalculateRent(TileInfo tile, int diceRoll)
	{
		var owner = GameSettings.ActivePlayers.Find(p => p.Id == tile.OwnerId);
		if (owner == null) return 0;
		if (tile.Group == PropertyGroup.Transport) { int c = 0; foreach (int t in owner.OwnedTiles) if (BoardData.Tiles[t].Group == PropertyGroup.Transport) c++; return c switch { 1 => 25, 2 => 50, 3 => 100, 4 => 200, _ => 25 }; }
		if (tile.Group == PropertyGroup.Utility) { int c = 0; foreach (int t in owner.OwnedTiles) if (BoardData.Tiles[t].Group == PropertyGroup.Utility) c++; return (c >= 2 ? 10 : 4) * diceRoll; }
		if (tile.HouseCount == 0) return tile.BaseRent;
		if (tile.HouseCount >= 1 && tile.HouseCount <= 4) return tile.HouseRent[tile.HouseCount - 1];
		return tile.HotelRent;
	}

	private void ResolveTileLanding(PlayerData player, TileInfo tile)
	{
		switch (tile.Type)
		{
			case TileType.Property:
				if (tile.OwnerId == -1)
				{
					if (player.IsAi) { if (player.Money >= tile.Price) BuyProperty(player, tile); else Log($"P{player.Id + 1} cannot afford {tile.Name}."); EndTurn(); }
					else { if (player.Money >= tile.Price && _buyModal != null) { _pendingPlayer = player; _pendingTile = tile; string r = tile.Group == PropertyGroup.Utility ? "4x/10x Dice" : $"P{tile.BaseRent:N0}"; _buyDetails.Text = $"{tile.Name}\nPrice: P{tile.Price:N0} | Base Rent: {r}"; _buyModal.Visible = true; return; } else { Log($"You cannot afford {tile.Name}."); EndTurn(); } }
					return;
				}
				else if (tile.OwnerId != player.Id) { var owner = GameSettings.ActivePlayers.Find(p => p.Id == tile.OwnerId); if (owner != null) { int rent = CalculateRent(tile, _lastDiceRoll); player.Money -= rent; owner.Money += rent; Log($"[color=red]P{player.Id + 1} paid P{rent:N0} rent to P{owner.Id + 1}![/color]"); UpdateAllSalnCards(); if (CheckBankruptcy(player)) { EndTurn(); return; } } }
				else Log($"P{player.Id + 1} visits own property.");
				break;
			case TileType.Tax: player.Money -= tile.Price; GameSettings.KabanNgBayan += tile.Price; UpdateKabanBadge(); Log($"[color=red]P{player.Id + 1} paid P{tile.Price:N0} tax to Kaban![/color]"); UpdateAllSalnCards(); if (CheckBankruptcy(player)) { EndTurn(); return; } break;
			case TileType.GoToJail: SendToJail(player); break;
			case TileType.Chance:
				if (player.IsAi) { DrawAndShowCard(player, CardData.DrawChance()); }
				else { _awaitingChanceClick = true; _dice.CanRoll = false; Log("[color=orange]Landed on CHANCE! Click the orange '?' deck on the board.[/color]"); }
				return;
			case TileType.CommunityChest:
				if (player.IsAi) { DrawAndShowCard(player, CardData.DrawChest()); }
				else { _awaitingChestClick = true; _dice.CanRoll = false; Log("[color=cyan]Landed on COMMUNITY CHEST! Click the blue '!' deck on the board.[/color]"); }
				return;
			case TileType.Jail: Log("Just visiting Kulungan."); break;
			case TileType.FreeParking: if (GameSettings.KabanNgBayan > 0) { int pot = GameSettings.KabanNgBayan; player.Money += pot; GameSettings.KabanNgBayan = 0; UpdateKabanBadge(); Log($"[b][color=gold]💰 KABAN JACKPOT! P{player.Id + 1} took P{pot:N0}![/color][/b]"); } else Log("Tambay sa Rally. Walang pondo."); break;
		}
		EndTurn();
	}

	private void OnChanceDeckPressed()
	{
		if (!_awaitingChanceClick) return;
		_awaitingChanceClick = false;
		DrawAndShowCard(GameSettings.ActivePlayers[_turnIndex], CardData.DrawChance());
	}

	private void OnChestDeckPressed()
	{
		if (!_awaitingChestClick) return;
		_awaitingChestClick = false;
		DrawAndShowCard(GameSettings.ActivePlayers[_turnIndex], CardData.DrawChest());
	}

	private void DrawAndShowCard(PlayerData player, GameCard card)
	{
		Log($"[url={card.TexturePath}][b][color=yellow]🔍 [CLICK TO ENLARGE: {card.Title}][/color][/b][/url]");
		if (!string.IsNullOrEmpty(card.TexturePath) && ResourceLoader.Exists(card.TexturePath))
		{
			Log($"[img width=180]{card.TexturePath}[/img]");
		}
		Log($"{card.Description.Replace('\n', ' ')}");

		switch (card.Action)
		{
			case CardActionType.Reward: player.Money += card.Value; break;
			case CardActionType.Fine: player.Money -= card.Value; GameSettings.KabanNgBayan += card.Value; UpdateKabanBadge(); CheckBankruptcy(player); break;
			case CardActionType.CollectFromAll:
				foreach (var o in GameSettings.ActivePlayers) if (o != player && !o.IsBankrupt) { int a = Math.Min(o.Money, card.Value); o.Money -= a; player.Money += a; CheckBankruptcy(o); }
				break;
			case CardActionType.PayToAll:
				foreach (var o in GameSettings.ActivePlayers) if (o != player && !o.IsBankrupt) { player.Money -= card.Value; o.Money += card.Value; if (CheckBankruptcy(player)) break; }
				break;
			case CardActionType.Teleport:
				_activeTokens[_turnIndex].TeleportTo(card.Value);
				if (card.Value == 0) { player.Money += 200; Log($"[color=green]P{player.Id + 1} collected P200 from GO![/color]"); }
				break;
			case CardActionType.AdvanceTo:
				var tk = _activeTokens[_turnIndex];
				if (tk.CurrentTileIndex > card.Value) { player.Money += 200; Log($"[color=green]P{player.Id + 1} passed GO! +P200[/color]"); }
				tk.TeleportTo(card.Value);
				break;
			case CardActionType.FineAndMoveBack:
				player.Money -= card.Value; GameSettings.KabanNgBayan += card.Value; UpdateKabanBadge(); CheckBankruptcy(player);
				_activeTokens[_turnIndex].TeleportTo((_activeTokens[_turnIndex].CurrentTileIndex - 2 + 40) % 40);
				break;
			case CardActionType.GoToJail:
				SendToJail(player); UpdateAllSalnCards();
				ShowModal(card.Title, card.Description, null, player.IsAi);
				return;
		}

		UpdateAllSalnCards();
		ShowModal(card.Title, card.Description, card.TexturePath, player.IsAi);
	}

	private void ShowModal(string title, string desc, string texturePath, bool isAi)
	{
		if (_cardModal == null) { EndTurn(); return; }
		if (_cardTitle != null) _cardTitle.Text = title;
		if (_cardDesc != null) _cardDesc.Text = desc;
		if (_cardImage != null)
		{
			if (!string.IsNullOrEmpty(texturePath) && ResourceLoader.Exists(texturePath))
			{
				_cardImage.Texture = GD.Load<Texture2D>(texturePath);
				_cardImage.Visible = true;
			}
			else _cardImage.Visible = false;
		}
		_cardModal.Modulate = Colors.Transparent;
		_cardModal.Visible = true;
		CreateTween().TweenProperty(_cardModal, "modulate:a", 1.0f, 0.15f);
		if (isAi) GetTree().CreateTimer(2.0f).Timeout += OnCardDismissed;
	}

	private void OnLogMetaClicked(Variant meta)
	{
		string path = meta.AsString();
		if (string.IsNullOrEmpty(path) || !ResourceLoader.Exists(path) || _cardModal == null) return;

		_isInspecting = true;
		ShowModal("INSPECT CARD", "", path, false);
	}

	private void OnCardDismissed()
	{
		if (_cardModal == null || !_cardModal.Visible) return;
		_cardModal.Visible = false;
		if (_isInspecting) { _isInspecting = false; return; }
		EndTurn();
	}

	private void BuyProperty(PlayerData p, TileInfo t) { p.Money -= t.Price; t.OwnerId = p.Id; p.OwnedTiles.Add(t.Index); Log($"[color=yellow]P{p.Id + 1} BOUGHT {t.Name} for P{t.Price:N0}![/color]"); }
	private void OnBuyConfirmed() { if (_pendingPlayer == null || _pendingTile == null) return; _buyModal.Visible = false; BuyProperty(_pendingPlayer, _pendingTile); _pendingPlayer = null; _pendingTile = null; EndTurn(); }
	private void OnPassConfirmed() { if (_pendingPlayer == null || _pendingTile == null) return; _buyModal.Visible = false; Log($"P{_pendingPlayer.Id + 1} passed on {_pendingTile.Name}."); _pendingPlayer = null; _pendingTile = null; EndTurn(); }

	private void EndTurn()
	{
		UpdateAllSalnCards();
		int alive = 0; PlayerData winner = null; foreach (var p in GameSettings.ActivePlayers) if (!p.IsBankrupt) { alive++; winner = p; }
		if (alive <= 1) { if (winner != null) Log($"[b][color=gold]🏆 GAME OVER! P{winner.Id + 1} WINS! 🏆[/color][/b]"); _dice.CanRoll = false; if (_jailModal != null) _jailModal.Visible = false; return; }
		GetTree().CreateTimer(1.0f).Timeout += () => {
			int a = 0; do { _turnIndex = (_turnIndex + 1) % GameSettings.ActivePlayers.Count; a++; if (a > 10) break; } while (GameSettings.ActivePlayers[_turnIndex].IsBankrupt);
			StartTurn();
		};
	}
}
