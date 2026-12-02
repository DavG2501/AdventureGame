namespace AdventureGame;

public class Item
{
	public string Name { get; }
	public string Description { get; }

	public Item(string name, string description)
	{
		Name = name;
		Description = description;
	}

	// NUEVO: Método virtual base
	public virtual bool TryUse(Player player, string? target, out string message)
	{
		message = $"You cannot use the {Name}.";
		return false;
	}
}