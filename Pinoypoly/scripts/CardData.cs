using Godot;
using System.Collections.Generic;

public enum CardActionType
{
	Reward,     // Bank pays player
	Fine,       // Player pays into Kaban ng Bayan
	Teleport,   // Snap to tile index (0 = GO, 10 = Jail)
	GoToJail    // Send straight to Jail
}

public class GameCard
{
	public string Title;
	public string Description;
	public CardActionType Action;
	public int Value;
	public string TexturePath;

	public GameCard(string title, string description, CardActionType action, int value, string texturePath = "")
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
		new("SWERTE!", "Nanalo sa PCSO Sweepstakes!\nCollect P150 mula sa Bangko.", CardActionType.Reward, 150),
		new("HULI KA!", "NCAP Violation sa EDSA!\nMagbayad ng P100 sa Kaban ng Bayan.", CardActionType.Fine, 100),
		new("BYAHE!", "Diretso sa START / GO.\nCollect P200 allowance.", CardActionType.Teleport, 0),
		new("KOTONG COP", "Huli sa counter-flow! Diretso sa Kulungan.\nDo not pass GO.", CardActionType.GoToJail, 10),
		new("TREAT SA TROPA", "Birthday mo! Libre sa milk tea.\nMagbayad ng P50 sa Kaban.", CardActionType.Fine, 50),
		new("PROMOTION!", "Salary increase sa BPO!\nCollect P100 mula sa Bangko.", CardActionType.Reward, 100)
	};

	public static List<GameCard> ChestCards = new()
	{
		new("BALIKBAYAN BOX!", "May padalang cash si Tita galing Dubai!\nCollect P200.", CardActionType.Reward, 200),
		new("BAGYO ONDOY", "Binaha ang bubong. Bayad sa repair ng bahay.\nMag-ambag ng P100 sa Kaban.", CardActionType.Fine, 100),
		new("13TH MONTH PAY", "Pumasok na ang inaabangang 13th month bonus!\nCollect P150 mula sa Bangko.", CardActionType.Reward, 150),
		new("AMBAG SA FIESTA", "Siningil ka ni Kapitan para sa pa-liga.\nMagbayad ng P50 sa Kaban.", CardActionType.Fine, 50),
		new("TAX REFUND", "May labis sa withholding tax mo!\nCollect P50.", CardActionType.Reward, 50),
		new("HOSPITAL BILL", "Na-dengue ang pinsan mo, ikaw nag-abono.\nMagbayad ng P120 sa Kaban.", CardActionType.Fine, 120)
	};

	static CardData()
	{
		_rng.Randomize();
	}

	public static GameCard DrawChance() => ChanceCards[_rng.RandiRange(0, ChanceCards.Count - 1)];
	public static GameCard DrawChest() => ChestCards[_rng.RandiRange(0, ChestCards.Count - 1)];
}
