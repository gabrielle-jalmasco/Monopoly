using Godot;
using System.Collections.Generic;

public enum CardActionType
{
	Reward,             // Bank pays player
	Fine,               // Player pays to Kaban ng Bayan
	Teleport,           // Snap to tile index
	AdvanceTo,          // Move forward (collects GO if passed)
	FineAndMoveBack,    // Pay fine and move back 2 tiles
	CollectFromAll,     // Every player pays this player
	PayToAll,           // Pay every active player
	GoToJail            // Send straight to Kulungan
}

public class GameCard
{
	public string Title;
	public string Description;
	public CardActionType Action;
	public int Value;
	public string TexturePath;

	public GameCard(string title, string description, CardActionType action, int value, string texturePath)
	{
		Title = title;
		Description = description;
		Action = action;
		Value = value;
		TexturePath = texturePath;
	}
}

public static class CardData
{
	private static RandomNumberGenerator _rng = new();

	public static List<GameCard> ChanceCards = new()
	{
		new("HULIDAP!", "Na-hulidap ka ng enforcer.\nPay a fine of P150.", CardActionType.Fine, 150, "res://assets/cards/chance/01.png"),
		new("SWERTE SA BULSA!", "Nakapulot ka ng P500 sa bulsa ng lumang pantalon.\nCollect P500.", CardActionType.Reward, 500, "res://assets/cards/chance/02.png"),
		new("INFLATION!", "Biglang tumaas ang presyo ng sibuyas at bigas.\nPay P50 for market adjustments.", CardActionType.Fine, 50, "res://assets/cards/chance/03.png"),
		new("BIYAHE SA AYALA", "Advance to Ayala Avenue.\nIf you pass GO, collect P200.", CardActionType.AdvanceTo, 34, "res://assets/cards/chance/04.png"),
		new("PA-MERIENDA", "Napagastos sa unexpected 'Pa-Merienda' ng tropa.\nPay P100 to the Bank.", CardActionType.Fine, 100, "res://assets/cards/chance/05.png"),
		new("BARANGAY RAFFLE", "Nanalo ka sa barangay raffle.\nCollect P300.", CardActionType.Reward, 300, "res://assets/cards/chance/06.png"),
		new("FLAT TIRE SA BAHA", "Na-flat-an ng gulong ang dyip mo sa gitna ng baha.\nPay P175 repair fee.", CardActionType.Fine, 175, "res://assets/cards/chance/07.png"),
		new("BANK ERROR", "Bank error in your favor!\nCollect P150.", CardActionType.Reward, 150, "res://assets/cards/chance/08.png"),
		new("HULI KA!", "Go directly to Jail.\nDo not pass GO.", CardActionType.GoToJail, 10, "res://assets/cards/chance/09.png"),
		new("NINONG SA BINYAG", "Napili kang tumayong Ninong/Ninang sa binyag.\nPay P150.", CardActionType.Fine, 150, "res://assets/cards/chance/10.png"),
		new("ONLINE BUDOL", "Bumili ka ng 'Budol' items online.\nPay P100.", CardActionType.Fine, 100, "res://assets/cards/chance/11.png")
	};

	public static List<GameCard> ChestCards = new()
	{
		new("BAYANIHAN SPIRIT", "Every player must give you P10 for a barangay fund-raiser.", CardActionType.CollectFromAll, 10, "res://assets/cards/community/01.png"),
		new("ARAW NG SAHOD", "Tuwing Araw ng Sahod.\nCollect P200 from the Bank.", CardActionType.Reward, 200, "res://assets/cards/community/02.png"),
		new("OSPINAL / GAMOT", "Nagkasakit dahil sa init ng panahon.\nPay P100 for hospital/meds.", CardActionType.Fine, 100, "res://assets/cards/community/03.png"),
		new("GRADUATION GIFT", "Graduation ng Anak.\nCollect P150 from the Bank as a graduation gift.", CardActionType.Reward, 150, "res://assets/cards/community/04.png"),
		new("FIESTA SA NAYON!", "Fiesta sa Nayon!\nPay P50 to every player to buy handa.", CardActionType.PayToAll, 50, "res://assets/cards/community/05.png"),
		new("SCHOOL AMBAGAN", "School Funds, ambagan per month.\nPay P50.", CardActionType.Fine, 50, "res://assets/cards/community/06.png"),
		new("BALIKBAYAN BOX", "May nag-padala ng Balikbayan Box mula sa Abroad!\nCollect P200 ($4 equivalent).", CardActionType.Reward, 200, "res://assets/cards/community/07.png"),
		new("TV GAME SHOW", "Nanalo sa TV Game Show.\nCollect P100.", CardActionType.Reward, 100, "res://assets/cards/community/08.png"),
		new("LTO REGISTRATION", "Nagparehistro ng sasakyan sa LTO.\nPay P100.", CardActionType.Fine, 100, "res://assets/cards/community/09.png"),
		new("WALANG VALID ID", "Hiningan ka ng 2 valid ID!\nPay P150 and move backwards 2 blocks.", CardActionType.FineAndMoveBack, 150, "res://assets/cards/community/10.png"),
		new("PASALUBONG", "May dumating na bisita galing probinsya na may dalang pasalubong.\nCollect P50.", CardActionType.Reward, 50, "res://assets/cards/community/11.png")
	};

	static CardData()
	{
		_rng.Randomize();
	}

	public static GameCard DrawChance() => ChanceCards[_rng.RandiRange(0, ChanceCards.Count - 1)];
	public static GameCard DrawChest() => ChestCards[_rng.RandiRange(0, ChestCards.Count - 1)];
}
