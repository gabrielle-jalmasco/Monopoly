using Godot;
using System.Collections.Generic;

public partial class PropertyHand : Control
{
	private HBoxContainer _cardContainer;
	private Label _emptyLabel;
	private Control _scrollContainer;
	private Tween _slideTween;
	private bool _isOpen = false;

	public override void _Ready()
	{
		ZIndex = 25;
		
		_scrollContainer = GetNode<Control>("PanelContainer/ScrollContainer");
		_cardContainer = GetNode<HBoxContainer>("PanelContainer/ScrollContainer/HBoxContainer");
		_emptyLabel = GetNode<Label>("PanelContainer/EmptyLabel");

		Visible = true;
		Position = new Vector2(Position.X, 648); // Hidden below screen
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo)
		{
			if (keyEvent.Keycode == Key.C)
			{
				ToggleHand();
			}
			else if (keyEvent.Keycode == Key.Escape && _isOpen)
			{
				CloseHand();
			}
		}
	}

	public void ToggleHand()
	{
		if (_isOpen)
			CloseHand();
		else
			OpenHand();
	}

	private void OpenHand()
	{
		_isOpen = true;
		PopulateCards();

		_slideTween?.Kill();
		_slideTween = CreateTween().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
		_slideTween.TweenProperty(this, "position:y", 420.0f, 0.3f);
	}

	private void CloseHand()
	{
		_isOpen = false;
		_slideTween?.Kill();
		_slideTween = CreateTween().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Cubic);
		_slideTween.TweenProperty(this, "position:y", 648.0f, 0.25f);
	}

	private void PopulateCards()
	{
		foreach (Node child in _cardContainer.GetChildren())
		{
			child.QueueFree();
		}

		var humanPlayer = GameSettings.ActivePlayers.Find(p => !p.IsAi);
		if (humanPlayer == null || humanPlayer.OwnedTiles.Count == 0)
		{
			_emptyLabel.Visible = true;
			_scrollContainer.Visible = false;
			return;
		}

		_emptyLabel.Visible = false;
		_scrollContainer.Visible = true;

		foreach (int tileIndex in humanPlayer.OwnedTiles)
		{
			var cardItem = new PropertyCardItem();
			_cardContainer.AddChild(cardItem);

			TileInfo info = BoardData.Tiles[tileIndex];
			cardItem.Setup(tileIndex, info);
		}
	}
}
