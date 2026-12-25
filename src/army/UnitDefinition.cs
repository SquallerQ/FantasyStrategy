
using Godot;

[GlobalClass]
public partial class UnitDefinition : Resource
{
  [Export]
  public string Id { get; set; } = "";

  [Export]
  public string DisplayName { get; set; } = "";

  [Export]
  public int MaxHealth { get; set; } = 1;

  [Export]
  public int Attack { get; set; } = 1;

  [Export]
  public int Defense { get; set; } = 1;

  [Export]
  public int MinDamage { get; set; } = 1;

  [Export]
  public int MaxDamage { get; set; } = 1;

  [Export]
  public int Speed { get; set; } = 1;

  [Export]
  public Texture2D Icon { get; set; }
}
