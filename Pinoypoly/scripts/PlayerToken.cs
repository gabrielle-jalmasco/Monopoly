using Godot;
using System.Collections.Generic;

public partial class PlayerToken : Node2D
{
    private Sprite2D _sprite;
    private readonly List<Vector2> _tilePositions = new();
    private int _currentTile = 0;
    private bool _isMoving;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");

        var tilesParent = GetParent().GetNode<Node2D>("BoardTiles");
        foreach (Node child in tilesParent.GetChildren())
        {
            if (child is Marker2D marker)
                _tilePositions.Add(marker.GlobalPosition);
        }

        var dice = GetParent().GetNode<PhysicsDice>("PhysicsDice");
        dice.DiceRolled += OnDiceRolled;
    }

    private async void OnDiceRolled(int steps)
    {
        if (_isMoving || _tilePositions.Count == 0) return;
        _isMoving = true;

        for (int i = 0; i < steps; i++)
        {
            _currentTile = (_currentTile + 1) % _tilePositions.Count;
            await HopTo(_tilePositions[_currentTile]);
        }

        _isMoving = false;
    }

    private async System.Threading.Tasks.Task HopTo(Vector2 targetPos)
    {
        float duration = 0.32f;
        float half = duration / 2f;

        var tween = CreateTween();

        // 1. Smooth slide to target space
        tween.TweenProperty(this, "global_position", targetPos, duration)
             .SetTrans(Tween.TransitionType.Sine)
             .SetEase(Tween.EaseType.InOut);

        // 2. High arc jump (up then down) synced with the slide
        tween.Parallel().TweenProperty(_sprite, "position:y", -40f, half)
             .SetTrans(Tween.TransitionType.Quad)
             .SetEase(Tween.EaseType.Out);

        tween.Chain().TweenProperty(_sprite, "position:y", 0f, half)
             .SetTrans(Tween.TransitionType.Quad)
             .SetEase(Tween.EaseType.In);

        await ToSignal(tween, Tween.SignalName.Finished);

        // Tiny pause on landing before next hop
        await ToSignal(GetTree().CreateTimer(0.06f), SceneTreeTimer.SignalName.Timeout);
    }
}