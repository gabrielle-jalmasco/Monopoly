using System.Collections.Generic;

public struct PlayerData
{
    public int Id;
    public bool IsAi;
}

public partial class GameSettings
{
    public static List<PlayerData> ActivePlayers = new()
    {
        new PlayerData { Id = 0, IsAi = false },
        new PlayerData { Id = 1, IsAi = true }
    };
}