using Godot;

public partial class MainMenu : Control
{
	[Export] private string _gameScenePath = "res://scenes/Game.tscn";

	public void OnStartPressed()
	{
		GetTree().ChangeSceneToFile(_gameScenePath);
	}

	public void OnQuitPressed()
	{
		GetTree().Quit();
	}
}
