using Godot;
using System.Collections.Generic;

public partial class PlayerToken : Node2D
{
	[Signal] public delegate void MoveFinishedEventHandler();

	private Sprite2D _sprite;
	private readonly List<Vector2> _tilePositions = new();
	private int _currentTile = 0;
	public int CurrentTileIndex => _currentTile;

	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");

		var tilesParent = GetParent().GetNode<Node2D>("BoardTiles");
		foreach (Node child in tilesParent.GetChildren())
		{
			if (child is Marker2D m) _tilePositions.Add(m.GlobalPosition);
		}

		if (_tilePositions.Count > 0) GlobalPosition = _tilePositions[0];
	}
	public void TeleportTo(int tileIndex)
	{
		if (_tilePositions.Count == 0) return;
		_currentTile = Mathf.Clamp(tileIndex, 0, _tilePositions.Count - 1);
		GlobalPosition = _tilePositions[_currentTile];
	}
	public async void MoveSteps(int steps)
	{
		for (int i = 0; i < steps; i++)
		{
			_currentTile = (_currentTile + 1) % _tilePositions.Count;
			await HopTo(_tilePositions[_currentTile]);
		}

		EmitSignal("MoveFinished");
	}

	private async System.Threading.Tasks.Task HopTo(Vector2 targetPos)
	{
		float duration = 0.28f;
		float half = duration / 2f;

		var tween = CreateTween();
		tween.TweenProperty(this, "global_position", targetPos, duration).SetTrans(Tween.TransitionType.Sine);
		tween.Parallel().TweenProperty(_sprite, "position:y", -35f, half).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
		tween.Chain().TweenProperty(_sprite, "position:y", 0f, half).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);

		await ToSignal(tween, Tween.SignalName.Finished);
		await ToSignal(GetTree().CreateTimer(0.04f), SceneTreeTimer.SignalName.Timeout);
	}
}
