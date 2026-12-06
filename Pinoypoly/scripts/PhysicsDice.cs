using Godot;

public partial class PhysicsDice : RigidBody2D
{
    [Signal] public delegate void DiceRolledEventHandler(int value);

    public bool CanRoll { get; set; } = true;

    private Sprite2D _sprite;
    private PhysicsMaterial _physMat;
    private readonly RandomNumberGenerator _rng = new();
    private bool _isDragging, _isRolling;
    private Vector2 _prevPos, _throwVelocity;
    private double _rollTimer, _animTimer, _settleTimer;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("DiceSprite");
        InputPickable = true;

        LinearDamp = 2.2f;
        AngularDamp = 2.2f;

        if (PhysicsMaterialOverride == null) PhysicsMaterialOverride = new PhysicsMaterial();
        _physMat = PhysicsMaterialOverride;
    }

    public override void _Input(InputEvent @event)
    {
        // Spacebar roll (Human)
        if (@event is InputEventKey k && k.Pressed && !k.Echo && k.Keycode == Key.Space)
        {
            if (!CanRoll || _isRolling || _isDragging) return;

            RollWithImpulse(
                impulse: new Vector2(_rng.RandfRange(-1, 1), _rng.RandfRange(-1, 1)).Normalized() * _rng.RandfRange(750, 1050),
                bounce: 0.75f
            );
        }

        if (!_isDragging) return;

        if (@event is InputEventMouseMotion)
        {
            Vector2 mousePos = GetGlobalMousePosition();
            Vector2 screen = GetViewportRect().Size;
            GlobalPosition = new Vector2(Mathf.Clamp(mousePos.X, 30, screen.X - 30), Mathf.Clamp(mousePos.Y, 30, screen.Y - 30));
        }
        else if (@event is InputEventMouseButton mb && !mb.Pressed && mb.ButtonIndex == MouseButton.Left)
        {
            _isDragging = false;
            Freeze = false;

            float speed = _throwVelocity.Length();
            float bounce = Mathf.Clamp(speed / 3000f + 0.2f, 0.2f, 0.7f);

            Vector2 impulse = _throwVelocity.LimitLength(1200);
            if (impulse.Length() < 50)
                impulse = new Vector2(_rng.RandfRange(-150, 150), _rng.RandfRange(-150, 150));

            RollWithImpulse(impulse, bounce);
        }
    }

    public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
    {
        // Click to drag (Human)
        if (!CanRoll) return;

        if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left && !_isRolling)
        {
            _isDragging = true;
            Freeze = true;
            LinearVelocity = Vector2.Zero;
            _prevPos = GlobalPosition;
        }
    }

    // Called by TurnManager for AI turns
    public void AiRoll()
    {
        if (_isRolling || _isDragging) return;

        RollWithImpulse(
            impulse: new Vector2(_rng.RandfRange(-1, 1), _rng.RandfRange(-1, 1)).Normalized() * _rng.RandfRange(750, 1050),
            bounce: 0.75f
        );
    }

    private void RollWithImpulse(Vector2 impulse, float bounce)
    {
        Freeze = false;
        _physMat.Bounce = bounce;
        ApplyImpulse(impulse);
        ApplyTorqueImpulse(_rng.RandfRange(-250, 250));

        _isRolling = true;
        _rollTimer = 1.0;
        _settleTimer = 0;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDragging)
        {
            _throwVelocity = (GlobalPosition - _prevPos) / (float)delta;
            _prevPos = GlobalPosition;
            return;
        }

        if (!_isRolling) return;
        _rollTimer -= delta;

        float speed = LinearVelocity.Length();

        _animTimer += delta;
        double animInterval = Mathf.Remap(speed, 0, 1000, 0.2f, 0.05f);
        if (_animTimer >= animInterval)
        {
            _sprite.Frame = _rng.RandiRange(1, 6);
            _animTimer = 0;
        }

        // Must be settled for 0.3s
        if (_rollTimer <= 0 && speed < 5f && Mathf.Abs(AngularVelocity) < 0.2f)
        {
            _settleTimer += delta;
            if (_settleTimer >= 0.3)
            {
                FinishRoll();
            }
        }
        else
        {
            _settleTimer = 0;
        }
    }

    private async void FinishRoll()
    {
        _isRolling = false;
        _settleTimer = 0;

        Freeze = true;
        LinearVelocity = Vector2.Zero;
        AngularVelocity = 0;

        int finalRoll = _rng.RandiRange(1, 6);
        _sprite.Frame = finalRoll;
        GD.Print($"Rolled: {finalRoll}");

        await ToSignal(GetTree().CreateTimer(0.4f), SceneTreeTimer.SignalName.Timeout);

        EmitSignal(SignalName.DiceRolled, finalRoll);
    }
}