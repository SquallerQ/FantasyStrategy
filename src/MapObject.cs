using Godot;
using System.Threading.Tasks;

public abstract partial class MapObject : Node2D
{
  [Export]
  public Godot.Collections.Array<Vector2I> Footprint { get; set; } = new Godot.Collections.Array<Vector2I> { Vector2I.Zero };

  [Export]
  public Vector2I InteractionOffset { get; set; } = Vector2I.Zero;

  public Vector2I AnchorCell { get; set; }

  public Vector2I InteractionCell => AnchorCell + InteractionOffset;

  public virtual bool RequiresStop => false;

  public virtual bool BlocksMovement => false;
  public virtual bool HasInteraction => true;
  public abstract Task InteractAsync(PlayerResources resources, Hero hero);
}
