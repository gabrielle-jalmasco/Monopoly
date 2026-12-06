using Godot;

public partial class PauseMenu : CanvasLayer
{
	[Export] private string _mainMenuPath = "res://main_menu.tscn";

	private Control _overlay;
	private HSlider _volumeSlider;
	private Button _quitButton;
	private int _masterBus;

	public override void _Ready()
	{
		_overlay = GetNode<Control>("Overlay");
		_volumeSlider = GetNode<HSlider>("Overlay/MenuBox/VolumeSlider");
		_quitButton = GetNode<Button>("Overlay/MenuBox/QuitButton");

		_masterBus = AudioServer.GetBusIndex("Master");

		// Sync slider to current volume using perceptual curve
		float currentDb = AudioServer.GetBusVolumeDb(_masterBus);
		_volumeSlider.Value = Mathf.Sqrt(Mathf.DbToLinear(currentDb));

		_volumeSlider.ValueChanged += OnVolumeChanged;
		_quitButton.Pressed += OnQuitPressed;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventKey key && key.Pressed && key.Keycode == Key.Escape)
		{
			TogglePause();
		}
	}

	private void TogglePause()
	{
		bool isPaused = !GetTree().Paused;
		GetTree().Paused = isPaused;
		_overlay.Visible = isPaused;
	}

	private void OnVolumeChanged(double value)
	{
		if (value <= 0.01)
		{
			AudioServer.SetBusMute(_masterBus, true);
		}
		else
		{
			AudioServer.SetBusMute(_masterBus, false);
			// Quadratic curve: makes slider adjustments sound natural to human ears
			float linear = Mathf.Pow((float)value, 2);
			AudioServer.SetBusVolumeDb(_masterBus, Mathf.LinearToDb(linear));
		}
	}

	private void OnQuitPressed()
	{
		GetTree().Paused = false; // Always unpause before changing scenes
		GetTree().ChangeSceneToFile(_mainMenuPath);
	}
}
