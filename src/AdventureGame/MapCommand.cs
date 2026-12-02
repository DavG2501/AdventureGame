using System;

namespace AdventureGame;

public class MapCommand : ICommand
{
	public string Verb => "MAP";

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length == 1)
		{
			message = string.Empty;
			return true;
		}

		message = $"{Verb} takes no arguments.";
		return false;
	}

	public void Execute(Player player, string target)
	{
		Console.WriteLine("Dungeon Map:");
		Console.WriteLine("  [Workshop] --- [Inner Hall]");
		Console.WriteLine("      |");
		Console.WriteLine("  [Storage]");
		Console.WriteLine("      | (Iron Door)");
		Console.WriteLine("  [Gallery] --- [Archive]");
		Console.WriteLine("      |");
		Console.WriteLine("  [Entrance]");
		Console.WriteLine();
		Console.WriteLine($"You are currently in: {player.CurrentRoom.Name}");
	}

	public string DescribeInterruptedAttempt()
	{
		return "You try to read a map in the dark, but you are completely lost.";
	}
}