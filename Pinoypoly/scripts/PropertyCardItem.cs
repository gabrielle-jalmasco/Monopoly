using Godot;

public partial class PropertyCardItem : Control
{
	private Control _cardVisual;
	private TextureRect _textureRect;
	private Tween _tween;

	public override void _Ready()
	{
		// Horizontal card: 210px wide, 140px tall (with 35px top padding for hover lift)
		CustomMinimumSize = new Vector2(210, 180);
		MouseFilter = MouseFilterEnum.Pass;

		_cardVisual = new Control
		{
			Size = new Vector2(210, 140),
			Position = new Vector2(0, 35), // Rests at bottom
			PivotOffset = new Vector2(105, 70),
			MouseFilter = MouseFilterEnum.Ignore
		};
		AddChild(_cardVisual);

		_textureRect = new TextureRect
		{
			Size = new Vector2(210, 140),
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
			MouseFilter = MouseFilterEnum.Ignore
		};
		_cardVisual.AddChild(_textureRect);

		MouseEntered += OnHoverEnter;
		MouseExited += OnHoverExit;
	}

	public void Setup(int tileIndex, TileInfo info)
	{
		string path = $"res://assets/cards/properties/tile_{tileIndex}.png";

		if (ResourceLoader.Exists(path))
		{
			_textureRect.Texture = GD.Load<Texture2D>(path);
		}
		else
		{
			// Fallback horizontal card if image is missing
			var bg = new ColorRect
			{
				Size = new Vector2(210, 140),
				Color = Colors.White,
				MouseFilter = MouseFilterEnum.Ignore
			};
			var header = new ColorRect
			{
				Size = new Vector2(210, 32),
				Color = new Color("#00cccc"),
				MouseFilter = MouseFilterEnum.Ignore
			};
			var label = new Label
			{
				Text = $"{info.Name}\nRent: P{info.Rent}",
				Position = new Vector2(5, 38),
				Size = new Vector2(200, 95),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				AutowrapMode = TextServer.AutowrapMode.Word,
				MouseFilter = MouseFilterEnum.Ignore
			};
			label.AddThemeColorOverride("font_color", Colors.Black);

			_cardVisual.AddChild(bg);
			_cardVisual.AddChild(header);
			_cardVisual.AddChild(label);
		}
	}

	private void OnHoverEnter()
	{
		ZIndex = 15;
		_tween?.Kill();
		_tween = CreateTween().SetParallel(true).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
		_tween.TweenProperty(_cardVisual, "position:y", 0.0f, 0.15f); // Floats up
		_tween.TweenProperty(_cardVisual, "scale", new Vector2(1.15f, 1.15f), 0.15f); // Enlarges
	}

	private void OnHoverExit()
	{
		ZIndex = 0;
		_tween?.Kill();
		_tween = CreateTween().SetParallel(true).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
		_tween.TweenProperty(_cardVisual, "position:y", 35.0f, 0.15f); // Sinks back down
		_tween.TweenProperty(_cardVisual, "scale", Vector2.One, 0.15f);
	}
}
