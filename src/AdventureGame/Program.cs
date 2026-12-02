using AdventureGame;
using System.Linq;
using static AdventureGame.ICommand;

public class Program
{
	public const string NORTH = "NORTH";
	public const string SOUTH = "SOUTH";
	public const string EAST = "EAST";
	public const string WEST = "WEST";
	public const string QUIT = "QUIT";

	public static void Main()
	{
		Room entrance = new Room("Entrance", "A dry stone chamber with daylight spilling through the doorway.");
		Room gallery = new Room("Gallery", "A long gallery lined with faded banners.");
		Room archive = new Room("Archive", "An archive whose shelves hold dust-covered chronicles.", false);
		Room storage = new Room("Storage", "A small storeroom with stacked wooden crates.");
		Room workshop = new Room("Workshop", "A quiet workshop lined with tools and benches.");
		Room innerHall = new Room("Inner Hall", "A quiet hall behind the workshop.");

		entrance.Connect(EAST, gallery);
		gallery.Connect(NORTH, archive);
		gallery.Connect(EAST, storage);
		workshop.Connect(EAST, innerHall);

		Item oldCoin = new Item("Old Coin", "A tarnished coin stamped with a forgotten crest.");
		Item brassToken = new Item("Brass Token", "A square brass token etched with a small tower.");
		Item copperRing = new Item("Copper Ring", "A small ring with a dull copper finish.");
		Lamp lamp = new Lamp("Lamp", "A sturdy oil lamp with a metal switch.");

		Item ironKey = new Item("Iron Key", "A cold iron key with a square bow.");
		Door ironDoor = new Door("Iron Door", ironKey);

		Weapon weapon = new Weapon("Weapon", "A balanced sword suited to fighting a Goblin.");
		Potion potion = new Potion("Potion", "A small vial of restorative medicine.");

		// NUEVO: Llave y Cofre del Tesoro
		Item chestKey = new Item("Chest Key", "A small brass key with a carved handle.");
		Item treasure = new Item("Treasure", "An ornate golden relic worth the journey.");
		TreasureChest chest = new TreasureChest("Treasure Chest", innerHall, chestKey, treasure);

		gallery.PlaceItem(oldCoin);
		gallery.PlaceItem(copperRing);
		gallery.PlaceItem(lamp);
		archive.PlaceItem(brassToken);
		archive.PlaceItem(ironKey);

		gallery.AttachDoor(EAST, ironDoor);

		Lever lever = new Lever("Lever", storage, workshop, NORTH);
		storage.PlaceInteractable(lever);

		storage.PlaceItem(weapon);
		workshop.PlaceItem(potion);

		Goblin goblin = new Goblin("Goblin", EAST);
		workshop.PlaceGoblin(goblin);

		// NUEVO: Colocar llave y cofre en InnerHall
		innerHall.PlaceItem(chestKey);
		innerHall.PlaceChest(chest);

		Player player = new Player(entrance);

		IReadOnlyList<ICommand> commands = new ICommand[]
		{
			new GoCommand(),
			new LookCommand(),
			new TakeCommand(),
			new DropCommand(),
			new InventoryCommand(),
			new UseCommand(),
			new OpenCommand(),
			new InteractCommand()
		};

		Console.WriteLine("Adventure Game — Treasure and Victory");
		Console.WriteLine($"Commands: {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {USE} <item name>, {OPEN} <object name>, {INTERACT} <object name>, {INVENTORY}, {QUIT}.");
		ShowRoom(player);

		while (true)
		{
			Console.Write("> ");
			string normalized = NormalizeInput(Console.ReadLine());

			if (normalized.Length == 0)
			{
				Console.WriteLine($"Enter {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {USE} <item name>, {OPEN} <object name>, {INTERACT} <object name>, {INVENTORY}, or {QUIT}.");
				continue;
			}

			string[] words = normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
			string verb = words[0];

			if (verb == QUIT)
			{
				if (words.Length != 1)
				{
					Console.WriteLine($"{QUIT} takes no arguments.");
					continue;
				}
				Console.WriteLine("You leave the dungeon.");
				break;
			}

			ICommand? selected = FindCommand(verb, commands);

			if (selected is null)
			{
				Console.WriteLine($"Unknown command. Use {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {USE} <item name>, {OPEN} <object name>, {INTERACT} <object name>, {INVENTORY}, or {QUIT}.");
				continue;
			}

			if (!selected.HasValidArguments(words, out string errorMessage))
			{
				Console.WriteLine(errorMessage);
				continue;
			}

			bool interrupted = false;
			if (!HasLight(player))
			{
				bool safeRetreat = verb == GO && words.Length > 1 && words[1] == player.ReturnDirection;

				bool safeLampReactivation = verb == USE &&
					UseCommand.TryParseArguments(string.Join(" ", words, 1, words.Length - 1), out string itemName, out string? targetName) &&
					targetName is null && player.FindItem(itemName) is Lamp p_lamp && !p_lamp.IsOn;

				if (!safeRetreat && !safeLampReactivation)
				{
					Console.WriteLine(selected.DescribeInterruptedAttempt());
					Console.WriteLine("A Grue devours you. You have been defeated.");
					player.Defeat();
					interrupted = true;
				}
			}

			if (!interrupted)
			{
				string target = words.Length > 1 ? string.Join(" ", words, 1, words.Length - 1) : string.Empty;
				selected.Execute(player, target);
			}

			if (player.IsDefeated)
			{
				break;
			}

			// NUEVO: Condición de Victoria
			if (player.Carries(treasure))
			{
				Console.WriteLine("You recovered the Treasure. Victory!");
				break;
			}
		}
	}

	private static ICommand? FindCommand(string verb, IReadOnlyList<ICommand> commands)
	{
		foreach (ICommand candidate in commands)
		{
			if (candidate.Verb == verb) return candidate;
		}
		return null;
	}

	public static string NormalizeInput(string? input)
	{
		return input?.Trim().ToUpperInvariant() ?? QUIT;
	}

	public static bool HasLight(Player player)
	{
		Room room = player.CurrentRoom;
		return room.IsLit ||
			player.Inventory.OfType<Lamp>().Any(lamp => lamp.IsOn) ||
			room.Items.OfType<Lamp>().Any(lamp => lamp.IsOn);
	}

	public static void ShowRoom(Player player)
	{
		if (!HasLight(player))
		{
			Console.WriteLine("It is dark. You cannot see the room or its contents.");
			return;
		}

		Room room = player.CurrentRoom;
		Console.WriteLine($"{room.Name}: {room.Description}");
		Console.WriteLine($"  {NORTH}: {room.North?.Name ?? "(none)"}");
		Console.WriteLine($"  {SOUTH}: {room.South?.Name ?? "(none)"}");
		Console.WriteLine($"   {EAST}: {room.East?.Name ?? "(none)"}");
		Console.WriteLine($"   {WEST}: {room.West?.Name ?? "(none)"}");

		if (room.Items.Count == 0)
		{
			Console.WriteLine("  Items: (none)");
		}
		else
		{
			string itemList = string.Join(", ", room.Items.Select(item => item.Name));
			Console.WriteLine($"  Items: {itemList}");
		}

		foreach (string direction in new[] { NORTH, SOUTH, EAST, WEST })
		{
			Door? door = room.GetDoor(direction);
			if (door is not null)
			{
				string state = door.IsOpen ? "open" : door.IsLocked ? "locked" : "closed";
				Console.WriteLine($"  {direction} door: {door.Name} ({state})");
			}
		}

		// MODIFICADO
		foreach (IInteractable interactable in room.Interactables)
		{
			Console.WriteLine($"  Mechanism: {interactable.Name} ({interactable.Status})");
		}

		foreach (Goblin goblin in room.Goblins)
		{
			Console.WriteLine($"  Creature: {goblin.Name}");
		}

		// NUEVO: Mostrar el Cofre
		if (room.Chest is TreasureChest chest)
		{
			string state = chest.IsOpen ? "open" : chest.IsLocked ? "locked" : "closed";
			Console.WriteLine($"  Container: {chest.Name} ({state})");
		}
	}

	public static void ShowInventory(Player player)
	{
		if (player.Inventory.Count == 0)
		{
			Console.WriteLine("Inventory: (empty)");
			return;
		}

		Console.WriteLine("Inventory:");
		foreach (Item item in player.Inventory)
		{
			Console.WriteLine($"  - {item.Name}: {item.Description}");
		}
	}

	public static void PreviewExit(Room fromRoom, string direction)
	{
		if (direction != NORTH && direction != SOUTH && direction != EAST && direction != WEST)
		{
			Console.WriteLine($"Unknown direction. Choose {NORTH}, {SOUTH}, {EAST}, or {WEST}.");
			return;
		}

		Room? neighbor = direction switch
		{
			NORTH => fromRoom.North,
			SOUTH => fromRoom.South,
			EAST => fromRoom.East,
			WEST => fromRoom.West,
			_ => null
		};

		if (neighbor is null)
		{
			Console.WriteLine($"There is no connected room {direction} of {fromRoom.Name}.");
			return;
		}

		Door? door = fromRoom.GetDoor(direction);
		if (door is not null && !door.IsOpen)
		{
			Console.WriteLine($"The {door.Name} blocks the passage {direction} from {fromRoom.Name}.");
			return;
		}

		Console.WriteLine($"Connected room {direction} of {fromRoom.Name}: {neighbor.Name}");
		Console.WriteLine($"Description: {neighbor.Description}");
	}
}