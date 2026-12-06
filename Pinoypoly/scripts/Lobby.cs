using Godot;

public partial class Lobby : Control
{
    private OptionButton _countBtn;
    private CheckBox _p2Ai, _p3Ai, _p4Ai;

    public override void _Ready()
    {
        _countBtn = GetNode<OptionButton>("Panel/VBox/PlayerCountBtn");
        _p2Ai = GetNode<CheckBox>("Panel/VBox/P2AiCheck");
        _p3Ai = GetNode<CheckBox>("Panel/VBox/P3AiCheck");
        _p4Ai = GetNode<CheckBox>("Panel/VBox/P4AiCheck");

        GetNode<Button>("Panel/VBox/StartGameBtn").Pressed += OnStartPressed;
    }

    private void OnStartPressed()
    {
        int count = _countBtn.Selected + 2; // 0 index = 2 players

        GameSettings.ActivePlayers.Clear();
        GameSettings.ActivePlayers.Add(new PlayerData { Id = 0, IsAi = false }); // P1 always human
        GameSettings.ActivePlayers.Add(new PlayerData { Id = 1, IsAi = _p2Ai.ButtonPressed });

        if (count >= 3)
            GameSettings.ActivePlayers.Add(new PlayerData { Id = 2, IsAi = _p3Ai.ButtonPressed });
        if (count == 4)
            GameSettings.ActivePlayers.Add(new PlayerData { Id = 3, IsAi = _p4Ai.ButtonPressed });

        GetTree().ChangeSceneToFile("res://scenes/Game.tscn");
    }
}