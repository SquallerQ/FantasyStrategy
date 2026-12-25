using Godot;

[GlobalClass]
public partial class UnitStack : Resource
{
  [Export]
  public UnitDefinition Definition { get; set; }

  [Export]
  public int Count { get; set; } = 1;
}
