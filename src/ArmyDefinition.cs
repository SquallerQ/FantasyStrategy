using Godot;

[GlobalClass]
public partial class ArmyDefinition : Resource
{
  [Export]
  public Godot.Collections.Array<UnitStack> Stacks { get; set; } = new Godot.Collections.Array<UnitStack>();
}
