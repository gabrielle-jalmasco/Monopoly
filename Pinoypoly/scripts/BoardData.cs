using System.Collections.Generic;

public enum TileType
{
	Go,
	Property,
	Tax,
	Jail,
	FreeParking,
	GoToJail,
	Special // Chance / Community Chest
}

public class TileInfo
{
	public int Index;
	public string Name;
	public TileType Type;
	public int Price;
	public int Rent;
	public int OwnerId = -1; // -1 = unowned / bank

	public TileInfo(int index, string name, TileType type, int price = 0, int rent = 0)
	{
		Index = index;
		Name = name;
		Type = type;
		Price = price;
		Rent = rent;
		OwnerId = -1;
	}
}

public static class BoardData
{
	public static List<TileInfo> Tiles = new();

	static BoardData()
	{
		ResetBoard();
	}

	public static void ResetBoard()
	{
		Tiles = new List<TileInfo>
		{
			// === BOTTOM ROW (Right to Left: Tiles 0 to 10) ===
			new(0,  "GO (Collect P200)",        TileType.Go),
			new(1,  "Dapitan St",               TileType.Property, 60,  2),
			new(2,  "Community Chest",          TileType.Special),
			new(3,  "M. Dela Fuente",           TileType.Property, 60,  4),
			new(4,  "Ghost Project (Tax)",      TileType.Tax,      200),
			new(5,  "MRT 3",                    TileType.Property, 200, 25),
			new(6,  "Maginhawa St",             TileType.Property, 100, 6),
			new(7,  "Chance",                   TileType.Special),
			new(8,  "Kapitolyo",                TileType.Property, 100, 6),
			new(9,  "Session Road",             TileType.Property, 120, 8),
			new(10, "Kulungan / Jail",          TileType.Jail),

			// === LEFT ROW (Bottom to Top: Tiles 11 to 20) ===
			new(11, "Wagas",                    TileType.Property, 140, 10),
			new(12, "Meralco",                  TileType.Property, 150, 10),
			new(13, "Colon St",                 TileType.Property, 140, 10),
			new(14, "Calle Crisologo",          TileType.Property, 160, 12),
			new(15, "LRT 1",                    TileType.Property, 200, 25),
			new(16, "Recto Avenue",             TileType.Property, 160, 14),
			new(17, "Community Chest",          TileType.Special),
			new(18, "Aurora Blvd",              TileType.Property, 180, 14),
			new(19, "España Blvd",              TileType.Property, 200, 16),
			new(20, "Rally / Free Parking",     TileType.FreeParking),

			// === TOP ROW (Left to Right: Tiles 21 to 30) ===
			new(21, "Tomas Morato",             TileType.Property, 220, 18),
			new(22, "Chance",                   TileType.Special),
			new(23, "Burgos Circle",            TileType.Property, 220, 18),
			new(24, "Katipunan Ave",            TileType.Property, 240, 20),
			new(25, "PNR",                      TileType.Property, 200, 25),
			new(26, "Greenbelt",                TileType.Property, 260, 22),
			new(27, "Bonifacio High St",        TileType.Property, 260, 22),
			new(28, "Maynilad",                 TileType.Property, 150, 10),
			new(29, "Alabang Town",             TileType.Property, 280, 24),
			new(30, "Go To Jail",               TileType.GoToJail),

			// === RIGHT ROW (Top to Bottom: Tiles 31 to 39) ===
			new(31, "Ortigas City",             TileType.Property, 280, 26),
			new(32, "Rockwell City",            TileType.Property, 280, 26),
			new(33, "Community Chest",          TileType.Special),
			new(34, "Ayala Avenue",             TileType.Property, 300, 28),
			new(35, "EDSA Bus",                 TileType.Property, 200, 25),
			new(36, "Chance",                   TileType.Special),
			new(37, "Forbes Park",              TileType.Property, 350, 35),
			new(38, "Kick Back (Tax)",          TileType.Tax,      100),
			new(39, "Dasmariñas Village",       TileType.Property, 400, 50)
		};
	}
}
