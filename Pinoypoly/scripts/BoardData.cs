using System.Collections.Generic;

public enum TileType
{
	Go,
	Property,
	Tax,
	Jail,
	FreeParking,
	GoToJail,
	Chance,
	CommunityChest
}

public enum PropertyGroup
{
	None,
	Brown,
	LightBlue,
	Pink,
	Orange,
	Red,
	Yellow,
	Green,
	DarkBlue,
	Transport,
	Utility
}

public class TileInfo
{
	public int Index;
	public string Name;
	public TileType Type;
	public PropertyGroup Group;
	public int Price;
	public int BaseRent;
	public int Rent => BaseRent; // Shortcut getter
	public int[] HouseRent; // [1 house, 2 houses, 3 houses, 4 houses]
	public int HotelRent;
	public int MortgageValue;
	public int HouseCost;
	public int HotelCost;
	public int HouseCount = 0; // 0 = unbuilt, 1-4 = houses, 5 = hotel
	public int OwnerId = -1;   // -1 = unowned / bank

	public TileInfo(
		int index, 
		string name, 
		TileType type, 
		PropertyGroup group = PropertyGroup.None,
		int price = 0, 
		int baseRent = 0, 
		int[] houseRent = null, 
		int hotelRent = 0, 
		int mortgage = 0, 
		int houseCost = 0, 
		int hotelCost = 0)
	{
		Index = index;
		Name = name;
		Type = type;
		Group = group;
		Price = price;
		BaseRent = baseRent;
		HouseRent = houseRent ?? new int[4];
		HotelRent = hotelRent;
		MortgageValue = mortgage;
		HouseCost = houseCost;
		HotelCost = hotelCost;
		HouseCount = 0;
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
			// === BOTTOM ROW (Tiles 0 to 10) ===
			new(0,  "GO (Collect P200)",        TileType.Go),
			new(1,  "Dapitan Street",           TileType.Property, PropertyGroup.Brown,     60,  4,  new[]{20, 60, 180, 320},   450,  30,  50,  50),
			new(2,  "Community Chest",          TileType.CommunityChest),
			new(3,  "M. Dela Fuente Street",    TileType.Property, PropertyGroup.Brown,     60,  6,  new[]{30, 90, 270, 400},   550,  30,  50,  50),
			new(4,  "Ghost Project (Tax)",      TileType.Tax,      PropertyGroup.None,      200),
			new(5,  "MRT-3 Line",               TileType.Property, PropertyGroup.Transport, 200, 25, null,                      0,    100),
			new(6,  "Maginhawa Street",         TileType.Property, PropertyGroup.LightBlue, 100, 8,  new[]{40, 100, 300, 450},  600,  50,  50,  50),
			new(7,  "Chance",                   TileType.Chance),
			new(8,  "Kapitolyo",                TileType.Property, PropertyGroup.LightBlue, 100, 8,  new[]{40, 100, 300, 450},  600,  50,  50,  50),
			new(9,  "Session Road",             TileType.Property, PropertyGroup.LightBlue, 120, 10, new[]{50, 150, 450, 625},  750,  60,  50,  50),
			new(10, "Kulungan / Jail",          TileType.Jail),

			// === LEFT ROW (Tiles 11 to 20) ===
			new(11, "Wagas",                    TileType.Property, PropertyGroup.Pink,      140, 14, new[]{70, 200, 550, 750},  950,  70,  100, 100),
			new(12, "Meralco",                  TileType.Property, PropertyGroup.Utility,   150, 0,  null,                      0,    75),
			new(13, "Colon St",                 TileType.Property, PropertyGroup.Pink,      140, 14, new[]{70, 200, 550, 750},  950,  70,  100, 100),
			new(14, "Calle Crisologo",          TileType.Property, PropertyGroup.Pink,      160, 16, new[]{80, 220, 600, 800},  1000, 80,  100, 100),
			new(15, "LRT Line 1",               TileType.Property, PropertyGroup.Transport, 200, 25, null,                      0,    100),
			new(16, "Recto Avenue",             TileType.Property, PropertyGroup.Orange,    160, 16, new[]{80, 220, 600, 800},  1000, 80,  100, 100),
			new(17, "Community Chest",          TileType.CommunityChest),
			new(18, "Aurora Boulevard",         TileType.Property, PropertyGroup.Orange,    180, 18, new[]{90, 250, 700, 875},  1050, 90,  100, 100),
			new(19, "España Boulevard",         TileType.Property, PropertyGroup.Orange,    200, 20, new[]{100, 300, 750, 925}, 1100, 100, 100, 100),
			new(20, "Rally / Free Parking",     TileType.FreeParking),

			// === TOP ROW (Tiles 21 to 30) ===
			new(21, "Tomas Morato",             TileType.Property, PropertyGroup.Red,       220, 20, new[]{100, 300, 750, 925}, 1100, 100, 150, 150),
			new(22, "Chance",                   TileType.Chance),
			new(23, "Burgos Circle",            TileType.Property, PropertyGroup.Red,       220, 22, new[]{110, 330, 800, 975}, 1150, 110, 150, 150),
			new(24, "Katipunan Avenue",         TileType.Property, PropertyGroup.Red,       240, 24, new[]{120, 360, 850, 1025},1200, 120, 150, 150),
			new(25, "PNR Railway",              TileType.Property, PropertyGroup.Transport, 200, 25, null,                      0,    100),
			new(26, "Greenbelt",                TileType.Property, PropertyGroup.Yellow,    260, 26, new[]{130, 390, 900, 1100},1275, 130, 150, 150),
			new(27, "Bonifacio High Street",    TileType.Property, PropertyGroup.Yellow,    260, 26, new[]{130, 390, 900, 1100},1275, 130, 150, 150),
			new(28, "Maynilad",                 TileType.Property, PropertyGroup.Utility,   150, 0,  null,                      0,    75),
			new(29, "Alabang Town Center",      TileType.Property, PropertyGroup.Yellow,    280, 28, new[]{150, 450, 1000, 1200},1400, 140, 150, 150),
			new(30, "Go To Jail",               TileType.GoToJail),

			// === RIGHT ROW (Tiles 31 to 39) ===
			new(31, "Ortigas Center",           TileType.Property, PropertyGroup.Green,     280, 32, new[]{175, 500, 1100, 1300},1500, 160, 200, 200),
			new(32, "Rockwell Center",          TileType.Property, PropertyGroup.Green,     280, 32, new[]{175, 500, 1100, 1300},1500, 160, 200, 200),
			new(33, "Community Chest",          TileType.CommunityChest),
			new(34, "Ayala Avenue",             TileType.Property, PropertyGroup.Green,     300, 30, new[]{150, 450, 1000, 1200},1400, 150, 200, 200),
			new(35, "EDSA Bus Carousel",        TileType.Property, PropertyGroup.Transport, 200, 25, null,                      0,    100),
			new(36, "Chance",                   TileType.Chance),
			new(37, "Forbes Park",              TileType.Property, PropertyGroup.DarkBlue,  350, 35, new[]{175, 500, 1100, 1300},1500, 175, 200, 200),
			new(38, "Kick Back (Tax)",          TileType.Tax,      PropertyGroup.None,      100),
			new(39, "Dasmariñas Village",       TileType.Property, PropertyGroup.DarkBlue,  400, 50, new[]{200, 600, 1400, 1700},2000, 200, 200, 200)
		};
	}
}
