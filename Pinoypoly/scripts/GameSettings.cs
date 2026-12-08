using Godot;
using System.Collections.Generic;

public class PlayerData
{
	public int Id;
	public bool IsAi;
	public int Money = 1500;
	public List<int> OwnedTiles = new();
	public bool IsBankrupt = false;
	public bool IsInJail = false;
	public int JailTurns = 0;
}

public static partial class GameSettings
{
	public static int KabanNgBayan = 100;

	public static List<PlayerData> ActivePlayers = new()
	{
		new PlayerData { Id = 0, IsAi = false, Money = 1500 },
		new PlayerData { Id = 1, IsAi = true,  Money = 1500 }
	};

	public static void ResetGame()
	{
		KabanNgBayan = 100;
		foreach (var p in ActivePlayers)
		{
			p.Money = 1500;
			p.OwnedTiles.Clear();
			p.IsBankrupt = false;
			p.IsInJail = false;
			p.JailTurns = 0;
		}
		BoardData.ResetBoard();
	}
}
